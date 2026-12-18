using System.Web.Mvc;

namespace DejaVu.Areas.Supplier
{
    public class SupplierAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Supplier";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Supplier_default",
                "Supplier/{controller}/{action}/{id}",
                new { action = "List", id = UrlParameter.Optional }
            );
        }
    }
}