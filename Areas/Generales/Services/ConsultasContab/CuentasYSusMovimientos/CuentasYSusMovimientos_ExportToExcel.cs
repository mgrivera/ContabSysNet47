
using ContabSysNet_Web.Areas.Generales.Models;
using ContabSysNet_Web.ModelosDatos_EF.code_first.contab;
using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Hosting;

namespace ContabSysNet_Web.Areas.Generales.Services.ConsultasContab.CuentasYSusMovimientos
{
    public class CuentasYSusMovimientos_ExportToExcel
    {
        public async Task<dynamic> LeerItemsYExportarAExcel(string userName, string selectedTemplate)
        {
            string message;

            // ----------------------------------------------------------------------------------------------------
            // nótese que sabemos el path en el cual se encuentran las plantillas 
            // y recibimos el nombre del selected template 
            string templatePath = $"~/Excel/Plantillas/ConsultasContab/CuentasYMovimientos/{selectedTemplate}";

            // agregamos el folder de la aplicación para que la dirección en el server esté (full) completa 
            string selectedTemplateFullPath = HostingEnvironment.MapPath(templatePath);

            if (!File.Exists(selectedTemplateFullPath))
            {
                message = $@"Error inespereado: no hemos podido leer la plantilla (Excel) que Ud. ha seleccionado en la lista: <br /> 
                             <b><em>{selectedTemplateFullPath}</b></em>.<br />";
                return new { error = true, message };
            }

            // ------------------------------------------------------------------------------------------------------
            // el directorio 'temp' debe existir, pues el resultado de este proceso es grabado, justamente, ahí 
            string resultsFolderPath = $"~/Excel/temp";
            string resultsFolderFullPath = HostingEnvironment.MapPath(resultsFolderPath);

            // ------------------------------------------------------------------------------------------------------
            // primero nos aseguramos de crear el directorio si no existe
            if (!Directory.Exists(resultsFolderFullPath))
            {
                Directory.CreateDirectory(resultsFolderFullPath);
            }

            // ------------------------------------------------------------------------------------------------------
            // ya sabemos que el directorio temp existe; ahora construimos el nombre del archivo que recibirá
            // el resultado de aplicar la plantilla  
            string[] pathsOutputFile = { resultsFolderFullPath, $"{selectedTemplate.Replace(".xlsx", "")}-{userName}.xlsx" };
            string outputFile = Path.Combine(pathsOutputFile);

            // ------------------------------------------------------------------------------------------------------
            // creamos una instancia del dbContext para leer los registros que fueron grabados para la consulta 
            // y para el usuario en particular 
            using var contabContext = new ContabContext();

            // ------------------------------------------------------------------------------------------------------
            // lo primero que hacemos es leer los items desde la tabla 'temp' 
            // Nota: en realidad es una tabla sql como cualquier otra, pero que usamos para registrar el resultado 
            // de la consulta y por usuario 
            var cuentasContablesYMovimientos = await contabContext.ConsultaCuentasYMovimientos_Movimientos
                                        .Where(x => x.ConsultaCuentasYMovimientos.NombreUsuario == userName)
                                        .OrderBy(x => x.ConsultaCuentasYMovimientos.Monedas.Simbolo)
                                        .ThenBy(x => x.ConsultaCuentasYMovimientos.CuentasContables.Cuenta)
                                        .ThenBy(x => x.Secuencia)
                                        .GroupJoin(
                                            contabContext.Asientos,

                                            movimiento => movimiento.AsientoID,
                                            asiento => asiento.NumeroAutomatico,

                                            (movimiento, asientos) => new { movimiento, asientos })
                                        .SelectMany(
                                            x => x.asientos.DefaultIfEmpty(), 
                                            (x, asiento) => new 
                                            {
                                                MonedaSimbolo = x.movimiento.ConsultaCuentasYMovimientos.Monedas.Simbolo,
                                                CuentaContable = x.movimiento.ConsultaCuentasYMovimientos.CuentasContables.Cuenta,
                                                CuentaContableNombre = x.movimiento.ConsultaCuentasYMovimientos.CuentasContables.Descripcion,
                                                MonedaOriginalSimbolo = asiento != null ? asiento.Monedas1.Simbolo : string.Empty,
                                                Comprobante = asiento != null ? asiento.Numero : default, 
                                                Tasa = asiento != null ? asiento.FactorDeCambio : 0, 
                                                x.movimiento.Secuencia,
                                                x.movimiento.Partida,
                                                x.movimiento.Fecha,
                                                x.movimiento.Descripcion,
                                                x.movimiento.Referencia,
                                                CentroCosto = x.movimiento.CentroCostoAbreviatura,
                                                x.movimiento.Monto, 
                                                Cia = asiento != null ? asiento.Cia : default
                                            })
                                        .ToListAsync();

            var movimientosExcelList = new List<CuentasYMovimientos_ExcelModel>();

            decimal saldoInicial = 0;
            decimal debe = 0;
            decimal haber = 0;
            decimal saldoactual = 0;

            string cuentaContable = "";
            string moneda = ""; 

            foreach (var movimiento in cuentasContablesYMovimientos)
            {
                saldoInicial = 0;
                debe = 0;
                haber = 0;

                // los movimientos vienen ordenados por cuenta contable
                // cuando la cuenta contable cambia, inicializamos el saldo actual en cero 
                // Nota: si el usuario pide una sola cuenta, puede venir en *varias* monedas
                // por eso rompemos por cuenta, pero también por moneda 
                if (movimiento.CuentaContable != cuentaContable || movimiento.MonedaSimbolo != moneda)
                    saldoactual = 0; 

                if (movimiento.Secuencia == 0)
                {
                    saldoInicial = movimiento.Monto;
                    saldoactual = saldoInicial; 
                } 
                else
                {
                    debe = movimiento.Monto >= 0 ? movimiento.Monto : 0;
                    haber = movimiento.Monto < 0 ? Math.Abs(movimiento.Monto) : 0;

                    saldoactual += debe - haber; 
                }

                var movimientoExcel = new CuentasYMovimientos_ExcelModel()
                {
                    MonedaSimbolo = movimiento.MonedaSimbolo,
                    CuentaContable = movimiento.CuentaContable,
                    CuentaContableNombre = movimiento.CuentaContableNombre,
                    Secuencia = movimiento.Secuencia, 
                    ComprobanteNumero = movimiento.Comprobante, 
                    PartidaNumero = movimiento.Partida,
                    MonedaOriginalSimbolo = movimiento.MonedaSimbolo,
                    Fecha = movimiento.Fecha,
                    Tasa = 900, 
                    Descripcion = movimiento.Descripcion,
                    Referencia = movimiento.Referencia,
                    CentroCosto = movimiento.CentroCosto,
                    SaldoAnterior = saldoInicial, 
                    Debe = debe, 
                    Haber = haber, 
                    Saldo = saldoactual, 
                    Cia = movimiento.Cia
                };

                movimientosExcelList.Add(movimientoExcel);

                // recuérdese que en este loop rompemos por cuenta contable (y por moneda)  
                cuentaContable = movimiento.CuentaContable;
                moneda = movimiento.MonedaSimbolo; 
            }

            // ------------------------------------------------------------------------------------------------------
            // recorremos la lista de movimientos, para dejar el saldo final *solo* en el último movimiento 
            // para cada moneda y cuenta contable
            // Nota: cada combinación: moneda-cuentaContable tendrá, normalmente, varios movimientos 
            cuentaContable = "";
            moneda = "";

            var listIndex = 0; 

            foreach (var movimiento in movimientosExcelList)
            {

                if (movimiento.CuentaContable == cuentaContable && movimiento.MonedaSimbolo == moneda)
                {
                    // el movimiento leído, es un movimiento de *la misma* moneda y cuenta del anterior 
                    // ponemos el saldo actual del *anterior* en cero 
                    movimientosExcelList[listIndex - 1].Saldo = 0; 
                } 
                    
                cuentaContable = movimiento.CuentaContable;
                moneda = movimiento.MonedaSimbolo;

                listIndex++; 
            }
                
            // ------------------------------------------------------------------------------------------------------
            // en consultas Contab, el usuario debe seleccionar una, y solo una, compañía Contab 
            // usamos la compañía en el 1er item en la lista, para leer el nombre de la compañía y mostrarlo 
            // en el Excel 
            string ciaContabNombre = string.Empty;
            int? ciaContabId = movimientosExcelList.Where(x => x.Cia != 0).FirstOrDefault()?.Cia; 

            if (ciaContabId is not null)
            {
                ciaContabNombre = await contabContext.Companias.Where(x => x.Numero ==  ciaContabId).Select(x => x.NombreCorto).FirstOrDefaultAsync();
            }

            // ------------------------------------------------------------------------------------------------------
            // pasamos la lista y los nombres de archivo (template y result) a MiniExcel para que aplique la plantilla 
            // y produzca el documento Excel 
            try
            {
                //1. By POCO
                var value = new
                {
                    ciaContabNombre, 
                    today = DateTime.Now.ToString("d-MMM-y H:m"),
                    report = movimientosExcelList
                };

                // con esta instrucción miniExcel graba la lista al documento Excel y registra el resultado en el directorio indicado 
                MiniExcel.SaveAsByTemplate(outputFile, selectedTemplateFullPath, value);
            }
            catch (Exception ex)
            {
                message = $"Error: se ha producido un error al intentar ejecutar esta función.<br />{ex.Message}";
                return new { error = true, message };
            }

            message = @$"Ok, el documento Excel fue construido en forma satisfactoria.<br /> 
                         En total, se han leído y convertido al formato Excel <b>{movimientosExcelList.Count}</b> registros.<br /> 
                         Ahora, Ud. debe hacer un <em>Click</em> en <em><b>Download</b></em> para copiar el archivo con los resultados a su PC. ";

            // Nota: regresamos *solo* el nombre del archivo, pues el path es *siempre* conocido: /Excel/Temp 
            outputFile = $"{$"{selectedTemplate.Replace(".xlsx", "")}-{userName}.xlsx"}"; 
            return new { error = false, message, download_fileName = outputFile }; 
        }
    }
}