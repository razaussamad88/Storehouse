using BusinessLayer;
using Microsoft.AspNet.Identity;
using System.Web.Mvc;
using DataLayer;
using System;

namespace DejaVu.Controllers
{
    public class SupplierController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Supplier";

            SupplierManager mgr = new SupplierManager();

            try
            {
                // inserting
                for (int i = 1; i <= 20; i++)
                {
                    mgr.SaveRecord(mgr.Create(i.ToString(), i.ToString(), null, 0, "", "", "", true));
                }

                mgr.GetPageRecords();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message + "\r\n" + ex.InnerException;
            }

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {

            }

            base.Dispose(disposing);
        }
    }
}