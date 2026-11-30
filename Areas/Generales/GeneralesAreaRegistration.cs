using System.Web.Mvc;

namespace ContabSysNet_Web.Areas.Generales
{
    public class GeneralesAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Generales";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Generales_default",
                "Generales/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}