using BusinessLayer;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Controllers
{
    //[BusinessModule("Supplier")]
    public class SupplierController : UIController<SupplierManager>, IUIController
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

        public ActionResult Add(object obj)
        {
            BusinessManager.Create(obj);

            InitView(EViewType.Add);

            return View();
        }

        public ActionResult Edit()
        {
            return base.Edit();
        }

        public ActionResult List(object obj)
        {
            IEnumerable<object> suppliers = BusinessManager.GetPageRecords();

            InitView(EViewType.List);

            return View(suppliers);
        }

        public ActionResult Search(object obj)
        {
            IEnumerable<object> suppliers = BusinessManager.GetPageRecords(10, 1);

            InitView(EViewType.List);

            return View(suppliers);
        }

        public ActionResult Issue(object obj)
        {
            throw new NotImplementedException();
        }

        public ActionResult Submit(object obj)
        {
            throw new NotImplementedException();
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