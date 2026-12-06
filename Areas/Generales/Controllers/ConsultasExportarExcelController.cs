using ContabSysNet_Web.Areas.Generales.Models;
using ContabSysNet_Web.Areas.Generales.Services.ConsultasContab.CuentasYSusMovimientos;
using ContabSysNet_Web.Services.Generales;
using System.Collections.Generic;
using System.Web.Hosting;
using System.Web.Mvc;

namespace ContabSysNet_Web.Areas.Generales.Controllers
{
    public class ConsultasExportarExcelController : Controller
    {
        // GET: Generales/ConsultasExportarExcel
        public ActionResult Index(string callingProcessName, string userName)
        {
            dynamic result;

            // con este método construímos el model para el view Index 
            result = BuildIndexViewModel(callingProcessName, userName, ""); 

            if (result.error)
            {
                // ocurrió algún error, de algún tipo, cuando se intentó construir el model para el view Index 
                // return new { error = true, viewName = "Results", message };
                if (result.viewModel == "Results")
                {
                    var model = new ResultsViewModel { PageSubTitle = result.pageSubTitle, SuccessResult = false };

                    var messageInfo = new MessageInfoViewModel
                    {
                        Show = true,
                        Text = result.message,
                        Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                    };

                    model.MessageInfo = messageInfo;

                    return View("Results", model); 
                }
                else
                {
                    return View("Index", result.model);
                }
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConstruirDatos(string selectedFileName, string callingProcessName, string userName, string pageSubTitle)
        {
            string message;
            dynamic result;
            MessageInfoViewModel finalMessage;

            MessageInfoViewModel messageInfo;

            if (string.IsNullOrWhiteSpace(selectedFileName) || 1 == 1)
            {
                message = "Ud. debe seleccionar una plantilla en la lista antes de hacer un click en <b>Construir datos</b>.";

                var model = new ExportarExcelViewModel
                {
                    CallingProcessName = callingProcessName,
                    UserName = userName,
                    PageSubTitle = pageSubTitle
                };

                messageInfo = new MessageInfoViewModel
                {
                    Show = true,
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                model.MessageInfo = messageInfo;

                // Handle missing selection (e.g., show an alert or return to view)
                return RedirectToAction("Index", new { callingProcessName,  userName });
            }

            // Start your processing using selectedFileName and userName
            var service = new CuentasYSusMovimientos_ExportToExcel(); 
            result = service.LeerItemsYExportarAExcel(userName, selectedFileName); 

            if (result.error)
            {
                message = $"Error: se ha producido un error al intentar ejecutar este proceso.<br />{result.message}";

                finalMessage = new MessageInfoViewModel
                {
                    Show = true,
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                ViewBag.MessageInfo = finalMessage;
                ViewBag.ShowSpinner = false;

                return RedirectToAction("Index", new { nombre, userName, subTitle });
            }

            message = result.message;

            finalMessage = new MessageInfoViewModel
            {
                Show = true,
                Text = message,
                Type = "alert-success"                   // alert-success, alert-danger, alert-warning, alert-info
            };

            ViewBag.MessageInfo = finalMessage;
            ViewBag.ShowSpinner = false;

            return RedirectToAction("Index", new { nombre, userName, subTitle });
        }

        // =======================================================================================
        // helper method para construir el model para el Index view 
        // Nota: en ciertos casos, solo regresamos un error para mostrar en el view Results 
        private dynamic BuildIndexViewModel(string callingProcessName, string userName, string previousMessage)
        {
            string message; 
            dynamic result;

            // -----------------------------------------------------------------------------------------------------------
            // obtenemos una lista de los files que existen en el directorio específico 
            // Nota: el directorio depende del nombre de la función; ej: cuentas contables y sus movimientos
            // CuentasYSusMovimientos
            string templatePath;
            string pageSubTitle = string.Empty; 

            switch (callingProcessName)
            {
                case "CuentasYSusMovimientos":

                    templatePath = $"~/Excel/Plantillas/ConsultasContab/CuentasYMovimientos";
                    pageSubTitle = "Contab - Cuentas y sus Movimientos";

                    break;

                default:
                    templatePath = "error";
                    break;
            }

            if (templatePath == "error")
            {
                message = "Error: aparentemente, el <em>nombre del proceso</em> pasado a esta página no es correcto.<br /> Por favor revise. ";
                return new { error = true, viewName = "Results", message, pageSubTitle };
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
                return new { error = true, viewName = "Results", message, pageSubTitle };
            }

            fileNames_list = result.fileNames_list;

            // ------------------------------------------------------------------------------------------------------
            // siempre seleccionamos el 1er file en la lista en forma automática 
            // normalmente, el usuario tendrá un solo template y esto hará innecesario que sea seleccionado 
            if (fileNames_list is null && fileNames_list.Count == 0)
            {
                message = @"Error: no hemos encontrado plantillas para efectuar esta conversión a Microsoft Excel.<br />
                            Las plantillas deben existir en el directorio correspondiente.<br /> 
                            Por favor revise.";
                return new { error = true, viewName = "Results", message, pageSubTitle };
            }

            // ------------------------------------------------------------------------------------------------------
            // Ok, todo ha funcionado bien hasta aquí
            // construirmos el model para el view Index y regresamos 
            var model = new ExportarExcelViewModel
            {
                CallingProcessName = callingProcessName,
                UserName = userName,
                PageSubTitle = pageSubTitle,

                // agregamos las lista de nombres de archivo (plantillas: documentos Excel) al model 
                FileNameList = fileNames_list
            };

            if (string.IsNullOrEmpty(previousMessage))
            {
                message = $@"Ok, este proceso ha logrado leer <b>{fileNames_list.Count}</b> plantillas para efectuar la conversión a Excel .<br />
                        Ahora Ud. debe seleccionar una plantilla en la lista y hacer un <em>click</em> en <em>Construir datos</em>.";

                var messageInfo = new MessageInfoViewModel
                {
                    Show = true,
                    Text = message,
                    Type = "alert-info"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                model.MessageInfo = messageInfo;

                // finalmente, regresamos con el model del Index view 
                return new { error = true, viewName = "Index", model };
            } 
            else
            {
                // viene un error desde el Results view 
                // lo regresamos en el model  
                var messageInfo = new MessageInfoViewModel
                {
                    Show = true,
                    Text = previousMessage,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                model.MessageInfo = messageInfo;

                // finalmente, regresamos con el model del Index view 
                return new { error = false, viewName = "Index", model };
            }
        }
    }
}