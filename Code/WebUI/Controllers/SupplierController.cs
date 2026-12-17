using BusinessLayer;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Controllers
{
    //[BusinessModule("Supplier")]
    public class SupplierController : BaseViewController<SupplierManager>, IBaseViewController
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Landing Page";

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

        public ActionResult Add()
        {
            return base.Add();
        }

        public ActionResult Edit()
        {
            return base.Edit();
        }

        public ActionResult List()
        {
            IEnumerable<object> suppliers = ModuleManager.GetPageRecords();

            base.List();

            return View(suppliers);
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