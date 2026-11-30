using ContabSysNet_Web.Areas.Generales.Models;
using System.Web.Mvc;

namespace ContabSysNet_Web.Areas.Generales.Controllers
{
    public class ConsultasExportarExcelController : Controller
    {
        // GET: Generales/ConsultasExportarExcel
        public ActionResult Index(string userName, string subTitle)
        {
            var model = new ExportarExcelViewModel
            {
                UserName = userName,
                SubTitle = string.IsNullOrWhiteSpace(subTitle) ? "Default Subtitle" : subTitle
            };

            return View(model);
        }
    }
}