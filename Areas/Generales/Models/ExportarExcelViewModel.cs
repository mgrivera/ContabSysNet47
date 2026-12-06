using ContabSysNet_Web.Services.Generales;
using System.Collections.Generic;

namespace ContabSysNet_Web.Areas.Generales.Models
{
    public class ExportarExcelViewModel
    {
        public string CallingProcessName { get; set; }
        public string UserName { get; set; }
        public string PageSubTitle { get; set; }
        public List<FileInfo_model> FileNameList { get; set; }
        public MessageInfoViewModel MessageInfo { get; set; }
    }
}