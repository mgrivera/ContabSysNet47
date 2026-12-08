using ContabSysNet_Web.Services.Generales;
using System;

namespace ContabSysNet_Web.Areas.Generales.Models
{
    public class ExcelModel
    {
        public string MonedaSimbolo { get; set; }
        public string CuentaContable { get; set; }
        public string CuentaContableNombre { get; set; }
        public short? Numero { get; set; }
        public string MonedaOriginalSimbolo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Tasa { get; set; }
        public string Descripcion { get; set; }
        public string Referencia { get; set; }
        public string CentroCosto { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal Saldo { get; set; }
    }
}