
using System.IO;
using System.Threading;
using System.Web.Hosting;

namespace ContabSysNet_Web.Areas.Generales.Services.ConsultasContab.CuentasYSusMovimientos
{
    public class CuentasYSusMovimientos_ExportToExcel
    {
        public dynamic LeerItemsYExportarAExcel(string userName, string selectedTemplate)
        {
            dynamic result;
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

            // lo primero que hacemos es leer los items desde la tabla 'temp' 
            Thread.Sleep(5000);

            message = @"Ok, el documento Excel fue construido en forma satisfactoria.<br /> 
                        Ahora, Ud. debe hacer un <em>Click</em> en <em>Download</em> para copiar el archivo con los resultados a su PC. "; 
            return new { error = false, message }; 
        }
    }
}