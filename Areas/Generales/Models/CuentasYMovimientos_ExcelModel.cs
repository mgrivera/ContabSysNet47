using ContabSysNet_Web.Services.Generales;
using MiniExcelLib.Core.Attributes;
using System;

namespace ContabSysNet_Web.Areas.Generales.Models
{
    public class CuentasYMovimientos_ExcelModel
    {
        public string MonedaSimbolo { get; set; }
        public string CuentaContable { get; set; }
        public string CuentaContableNombre { get; set; }
        public short Secuencia { get; set; }
        public short? ComprobanteNumero { get; set; }
        public short? PartidaNumero { get; set; }
        public string MonedaOriginalSimbolo { get; set; }

        [MiniExcelFormat("dd-MMM-yy")]
        public DateTime Fecha { get; set; }
        public decimal Tasa { get; set; }
        public string Descripcion { get; set; }
        public string Referencia { get; set; }
        public string CentroCosto { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal Saldo { get; set; }
        public int? Cia { get; set; }
    }
}