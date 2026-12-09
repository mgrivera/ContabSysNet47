using ContabSysNet_Web.Services.Generales;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;

namespace ContabSysNet_Web.Areas.Generales.Models
{
    public class ResultsViewModel
    {
        public string CallingProcessName { get; set; }
        public string UserName { get; set; }
        public string PageSubTitle { get; set; }
        public bool SuccessResult { get; set; }

        // este es el nombre del Excel document construido 
        // Nota: siempre estará en: /Excel/Temp 
        public string Download_FileName { get; set; }

        public MessageInfoViewModel MessageInfo { get; set; }
    }
}