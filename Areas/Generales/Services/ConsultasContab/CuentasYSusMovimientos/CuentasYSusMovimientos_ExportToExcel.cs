
using ContabSysNet_Web.Areas.Generales.Models;
using ContabSysNet_Web.ModelosDatos_EF.code_first.contab;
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
            string templateFullPath = HostingEnvironment.MapPath(templatePath);

            if (!File.Exists(templateFullPath))
            {
                message = $@"Error inespereado: no hemos podido leer la plantilla (Excel) que Ud. ha seleccionado en la lista: <b><em>{templateFullPath}</b></em>.<br />";
                return new { error = true, message };
            }

            using var contabContext = new ContabContext();

            // lo primero que hacemos es leer los items desde la tabla 'temp' 
            //var contabContext = new ContabContext();

            //var cuentasYMovimientos = await contabContext.ConsultaCuentasYMovimientos_Movimientos.AsNoTracking()
            //                                                                                   .OrderBy(x => x.ConsultaCuentasYMovimientos.CuentasContables.Cuenta) 
            //                                                                                   .ThenBy(x => x.Secuencia)
            //                                                                                   .Where(x => x.ConsultaCuentasYMovimientos.NombreUsuario == userName)
            //                                                                                   .Select(x => new
            //                                                                                   {
            //                                                                                       MonedaSimbolo = x.ConsultaCuentasYMovimientos.Monedas.Simbolo,
            //                                                                                       CuentaContable = x.ConsultaCuentasYMovimientos.CuentasContables.Cuenta,
            //                                                                                       CuentaContableNombre = x.ConsultaCuentasYMovimientos.CuentasContables.Descripcion,
            //                                                                                       x.Secuencia, 
            //                                                                                       x.Partida,
            //                                                                                       x.Fecha,
            //                                                                                       x.Descripcion,
            //                                                                                       x.Referencia,
            //                                                                                       CentroCosto = x.CentroCostoAbreviatura,
            //                                                                                       x.Monto
            //                                                                                   })
            //                                                                                   .ToListAsync();

            var cuentasContablesYMovimientos = await contabContext.ConsultaCuentasYMovimientos_Movimientos
                                        .Where(x => x.ConsultaCuentasYMovimientos.NombreUsuario == userName)
                                        .OrderBy(x => x.ConsultaCuentasYMovimientos.Monedas.Simbolo)
                                        .ThenBy(x => x.ConsultaCuentasYMovimientos.CuentasContables.Cuenta)
                                        .ThenBy(x => x.Secuencia)
                                        .Join(
                                            contabContext.Asientos,

                                            movimiento => movimiento.AsientoID,
                                            asiento => asiento.NumeroAutomatico,

                                            (movimiento, asiento) => new
                                            {
                                                MonedaSimbolo = movimiento.ConsultaCuentasYMovimientos.Monedas.Simbolo,
                                                CuentaContable = movimiento.ConsultaCuentasYMovimientos.CuentasContables.Cuenta,
                                                CuentaContableNombre = movimiento.ConsultaCuentasYMovimientos.CuentasContables.Descripcion,
                                                MonedaOriginalSimbolo = asiento.Monedas1.Simbolo, 
                                                Tasa = asiento.FactorDeCambio, 
                                                movimiento.Secuencia,
                                                movimiento.Partida,
                                                movimiento.Fecha,
                                                movimiento.Descripcion,
                                                movimiento.Referencia,
                                                CentroCosto = movimiento.CentroCostoAbreviatura,
                                                movimiento.Monto
                                            })
                                        .ToListAsync();

            var movimientosExcelList = new List<ExcelModel>();

            decimal saldoInicial = 0;
            decimal debe = 0;
            decimal haber = 0;
            decimal saldoactual = 0;

            string cuentaContable = ""; 

            foreach (var movimiento in cuentasContablesYMovimientos)
            {
                saldoInicial = 0;
                debe = 0;
                haber = 0;

                // los movimientos vienen ordenados por cuenta contable
                // cuando la cuenta contable cambia, inicializamos el saldo actual en cero 
                if (movimiento.CuentaContable != cuentaContable)
                    saldoactual = 0; 

                if (movimiento.Secuencia == 0)
                {
                    saldoInicial = movimiento.Monto;
                    saldoactual = saldoInicial; 
                } 
                else
                {
                    debe = movimiento.Monto >= 0 ? movimiento.Monto : 0;
                    haber = movimiento.Monto < 0 ? movimiento.Monto : 0;

                    saldoactual += debe - haber; 
                }

                var movimientoExcel = new ExcelModel()
                {
                    MonedaSimbolo = movimiento.MonedaSimbolo,
                    CuentaContable = movimiento.CuentaContable,
                    CuentaContableNombre = movimiento.CuentaContableNombre,
                    Numero = movimiento.Partida,
                    MonedaOriginalSimbolo = movimiento.MonedaSimbolo,
                    Fecha = movimiento.Fecha,
                    Tasa = 900, 
                    Descripcion = movimiento.Descripcion,
                    Referencia = movimiento.Referencia,
                    CentroCosto = movimiento.CentroCosto,
                    SaldoAnterior = saldoInicial, 
                    Debe = debe, 
                    Haber = haber, 
                    Saldo = saldoactual
                };

                movimientosExcelList.Add(movimientoExcel);

                // recuérdese que en este loop rompemos por cuenta contable 
                cuentaContable = movimiento.CuentaContable; 
            }

            message = @"Ok, el documento Excel fue construido en forma satisfactoria.<br /> 
                        Ahora, Ud. debe hacer un <em>Click</em> en <em>Download</em> para copiar el archivo con los resultados a su PC. "; 
            return new { error = false, message }; 
        }
    }
}





//public int ID { get; set; }
//public int ParentID { get; set; }
//public short Secuencia { get; set; }
//public int AsientoID { get; set; }
//public int CuentaContableID { get; set; }
//public short? Partida { get; set; }
//public DateTime Fecha { get; set; }
//public string Referencia { get; set; }
//public string Descripcion { get; set; }
//public decimal Monto { get; set; }
//public string CentroCostoAbreviatura { get; set; }



//public int ID { get; set; }
//public int CuentaContableID { get; set; }
//public int Moneda { get; set; }
//public short CantMovtos { get; set; }
//public string NombreUsuario { get; set; }
//public virtual CuentasContables CuentasContables { get; set; }
//public virtual Monedas Monedas { get; set; }
//[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
//public virtual ICollection<ConsultaCuentasYMovimientos_Movimientos> ConsultaCuentasYMovimientos_Movimientos { get; set; }
