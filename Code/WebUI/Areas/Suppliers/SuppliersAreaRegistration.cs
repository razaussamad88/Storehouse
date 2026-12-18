using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers
{
    public class SuppliersAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Suppliers";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Suppliers_default",
                "Suppliers/{controller}/{action}/{key}",
                new { action = "List", key = UrlParameter.Optional }
            );
        }
    }
}