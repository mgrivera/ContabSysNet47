using ContabSysNet_Web.Areas.Generales.Models;
using ContabSysNet_Web.Services.Generales;
using System.Collections.Generic;
using System.Web.Hosting;
using System.Web.Mvc;

namespace ContabSysNet_Web.Areas.Generales.Controllers
{
    public class ConsultasExportarExcelController : Controller
    {
        // GET: Generales/ConsultasExportarExcel
        public ActionResult Index(string nombre, string userName, string subTitle)
        {
            dynamic result;
            string message; 

            var model = new ExportarExcelViewModel
            {
                Nombre = nombre, 
                UserName = userName,
                SubTitle = string.IsNullOrWhiteSpace(subTitle) ? "Default Subtitle" : subTitle
            };

            // obtenemos una lista de los files que existen en el directorio específico 
            // Nota: el directorio depende del nombre de la función; ej: cuentas contables y sus movimientos
            // CuentasYSusMovimientos
            string templatePath;

            switch (model.Nombre)
            {
                case "CuentasYSusMovimientos":
                    templatePath = $"~/Excel/Plantillas/ConsultasContab/CuentasYMovimientos";
                    break;

                default:
                    templatePath = "error";
                    break;
            }

            if (templatePath == "error")
            {
                message = "Error: aparentemente, el nombre de la consulta pasado a esta página no es correcto.<br /> Por favor revise. ";

                var messageInfo = new MessageInfo
                {
                    Show = true,
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                ViewBag.MessageInfo = messageInfo;
                ViewBag.ShowSpinner = false; 

                model.FileNameList = new List<FileInfo_model>();

                return View(model);
            }

            // agregamos el folder de la aplicación para que la dirección en el server esté (full) completa 
            string templateFullPath = HostingEnvironment.MapPath(templatePath);

            // usamos el nombre para leer la(s) plantilla desde el folder específico 
            List<FileInfo_model> fileNames_list;
            string searchPattern = "*.xlsx";

            result = GetFileNamesFromDir.GetFiles(templateFullPath, searchPattern);

            if (result.error)
            {
                message = $"Error: se ha producido un error al intentar leer las plantillas que existen para este proceso.<br />{result.message}"; 

                var messageInfo = new MessageInfo
                {
                    Show = true, 
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                ViewBag.MessageInfo = messageInfo;
                ViewBag.ShowSpinner = false;

                model.FileNameList = new List<FileInfo_model>();

                return View(model);
            }

            fileNames_list = result.fileNames_list;

            // este method puede ejecutarse por redirect desde otro
            // en ese caso, puede venir un message que mostrar al usuario 
            string messageType = TempData["MessageType"] as string ?? string.Empty;
            string messageText = TempData["MessageText"] as string ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(messageText) || !string.IsNullOrWhiteSpace(messageType))
            {
                var messageInfo = new MessageInfo
                {
                    Show = true,
                    Text = messageText,
                    Type = messageType                   // alert-success, alert-danger, alert-warning, alert-info
                };

                ViewBag.MessageInfo = messageInfo;
                ViewBag.ShowSpinner = false;

                model.FileNameList = fileNames_list;

                return View(model);
            }

            // ------------------------------------------------------------------------------------------------------
            // siempre seleccionamos el 1er file en la lista en forma automática 
            // normalmente, el usuario tendrá un solo template y esto hará innecesario que sea seleccionado 
            if (fileNames_list is null && fileNames_list.Count == 0)
            {
                message = @"Error: no hemos encontrado plantillas para efectuar esta conversión a Microsoft Excel.<br />
                            Las plantillas deben existir en el directorio correspondiente.<br /> 
                            Por favor revise."; 

                var messageInfo = new MessageInfo
                {
                    Show = true,
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                ViewBag.MessageInfo = messageInfo;

                model.FileNameList = new List<FileInfo_model>();
                ViewBag.ShowSpinner = false;

                return View(model);
            }

            message = $@"Ok, este proceso ha logrado leer <b>{fileNames_list.Count}</b> plantillas para efectuar la conversión a Excel .<br />
                        Ahora Ud. debe seleccionar una plantilla en la lista y hacer un <em>click</em> en <em>Construir datos</em>.";

            var messageFinal = new MessageInfo
            {
                Show = true,
                Text = message,
                Type = "alert-info"                   // alert-success, alert-danger, alert-warning, alert-info
            };

            ViewBag.MessageInfo = messageFinal;
            ViewBag.ShowSpinner = false;

            // agregamos las lista de nombres de archivo (plantillas: documentos Excel) al model 
            model.FileNameList = fileNames_list;

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConstruirDatos(string selectedFileName, string nombre, string userName, string subTitle)
        {
            string message; 

            if (string.IsNullOrWhiteSpace(selectedFileName) || 1 == 1)
            {
                TempData["MessageType"] = "alert-danger";
                TempData["MessageText"] = "Ud. debe seleccionar una plantilla en la lista antes de hacer un click en <b>Construir datos</b>.";

                // Handle missing selection (e.g., show an alert or return to view)
                return RedirectToAction("Index", new { nombre,  userName, subTitle });
            }

            // Start your processing using selectedFileName and userName
            // ProcessFile(selectedFileName, userName);

            message = $@"Ok, el resultado de la consulta ha sido exportado a un documento Excel.<br />
                         Por favor haga un <em>click</em> en <em>Download</em> para guardar el archivo en su PC.";

            var messageFinal = new MessageInfo
            {
                Show = true,
                Text = message,
                Type = "alert-success"                   // alert-success, alert-danger, alert-warning, alert-info
            };

            ViewBag.MessageInfo = messageFinal;
            ViewBag.ShowSpinner = false;

            return RedirectToAction("Index", new { nombre, userName, subTitle });
        }





















        public class MessageInfo
        {
            public bool Show { get; set; }
            public string Text { get; set; }
            public string Type { get; set; }
        }
    }
}