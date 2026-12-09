using ContabSysNet_Web.Areas.Generales.Models;
using ContabSysNet_Web.Areas.Generales.Services.ConsultasContab.CuentasYSusMovimientos;
using ContabSysNet_Web.Services.Generales;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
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
                if (result.viewName == "Results")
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

            return View("Index", result.model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(string selectedFileName, string callingProcessName, string userName, string pageSubTitle)
        {
            string message;
            dynamic result;

            MessageInfoViewModel messageInfo;
            ResultsViewModel model;

            // el usuario ha debido seleccionar un file (template) en la lista 
            if (string.IsNullOrWhiteSpace(selectedFileName))
            {
                message = "Ud. debe seleccionar una plantilla en la lista antes de hacer un click en <em><b>Construir datos y exportar a Excel</b></em>.";

                // con este método construímos el model para el view Index 
                // la idea es construir la lista de files (templates) para el Index view 
                result = BuildIndexViewModel(callingProcessName, userName, message);

                if (result.error)
                {
                    // ocurrió algún error, de algún tipo, cuando se intentó construir el model para el view Index 
                    // return new { error = true, viewName = "Results", message };
                    if (result.viewName == "Results")
                    {
                        model = new ResultsViewModel { PageSubTitle = pageSubTitle, SuccessResult = false };

                        messageInfo = new MessageInfoViewModel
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

            // Start your processing using selectedFileName and userName
            var service = new CuentasYSusMovimientos_ExportToExcel(); 
            result = await service.LeerItemsYExportarAExcel(userName, selectedFileName);

            if (result.error)
            {
                message = $"Error: se ha producido un error al intentar ejecutar este proceso.<br />{result.message}<br />Por favor revise. ";

                model = new ResultsViewModel { PageSubTitle = pageSubTitle, SuccessResult = false };

                messageInfo = new MessageInfoViewModel
                {
                    Show = true,
                    Text = message,
                    Type = "alert-danger"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                model.MessageInfo = messageInfo;

                return View("Results", model);
            }

            message = result.message;

            // -------------------------------------------------------------------------------------------------------------------
            // este es el nombre del documento Excel construido. 
            // Nota: siempre estará en: /Excel/Temp 
            string Download_FileName = result.download_fileName; 

            // Nota: las propiedades: CallingProcessName & UserName *solo* son usadas cuando Results muestra un resultado positivo y permite 
            // regresar al Index para ejecutar todo el proceso nuevamente 
            model = new ResultsViewModel 
            { 
                PageSubTitle = pageSubTitle, 
                SuccessResult = true, CallingProcessName = callingProcessName, 
                Download_FileName = Download_FileName, 
                UserName = userName 
            };

            messageInfo = new MessageInfoViewModel
            {
                Show = true,
                Text = message,
                Type = "alert-success"                   // alert-success, alert-danger, alert-warning, alert-info
            };

            model.MessageInfo = messageInfo;

            return View("Results", model);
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
            if (fileNames_list is null || fileNames_list.Count == 0)
            {
                message = @"Error: no hemos encontrado plantillas para efectuar esta conversión a Microsoft Excel.<br />
                            Las plantillas deben existir en el directorio correspondiente.<br /> 
                            Por favor revise.";
                return new { error = true, viewName = "Results", message, pageSubTitle };
            }

            // ------------------------------------------------------------------------------------------------------
            // Ok, todo ha funcionado bien hasta aquí
            // construirmos el model para el view Index y regresamos 
            var model = new IndexViewModel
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
                        Ahora Ud. debe seleccionar una plantilla en la lista y hacer un <em>click</em> en <em>Construir datos y exportar a Excel</em>.";

                var messageInfo = new MessageInfoViewModel
                {
                    Show = true,
                    Text = message,
                    Type = "alert-info"                   // alert-success, alert-danger, alert-warning, alert-info
                };

                model.MessageInfo = messageInfo;

                // finalmente, regresamos con el model del Index view 
                return new { error = false, viewName = "Index", model };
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
                return new { error = true, viewName = "Index", model };
            }
        }

    [HttpGet]
    public ActionResult DownloadFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Missing file name.");
        }

        // 1. Strip any directory segments (e.g., "../../Web.config" -> "Web.config")
        var safeFileName = Path.GetFileName(fileName);

        // 2. Enforce expected extension (optional but helpful for export endpoints)
        if (!string.Equals(Path.GetExtension(safeFileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Invalid file type.");
        }

        // 3. Resolve canonical export directory and target file path
        var exportRoot = Path.GetFullPath(Server.MapPath("~/Excel/Temp")) + Path.DirectorySeparatorChar;
        var candidatePath = Path.GetFullPath(Path.Combine(exportRoot, safeFileName));

        // 4. Confirm the resolved path stays strictly inside the export directory
        if (!candidatePath.StartsWith(exportRoot, StringComparison.OrdinalIgnoreCase))
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.Forbidden, "Invalid file path.");
        }

        if (!System.IO.File.Exists(candidatePath))
        {
            return HttpNotFound();
        }

        const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        return File(candidatePath, contentType, safeFileName);
    }
}
}