using ContabSysNet_Web.Services.Generales;
using System.Collections.Generic;

namespace ContabSysNet_Web.Areas.Generales.Models
{
    public class ExportarExcelViewModel
    {
        public string ApplicationPath { get; set; }
        public string Nombre { get; set; }
        public string UserName { get; set; }
        public string SubTitle { get; set; }
        public List<FileInfo_model> FileNameList { get; set; }
    }
}