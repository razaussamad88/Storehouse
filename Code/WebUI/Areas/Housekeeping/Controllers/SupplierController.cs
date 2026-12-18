using BusinessLayer.HousekeepingManager;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Housekeeping.Controllers
{
    //[BusinessModule("Supplier")]
    public class SupplierController : UIController<SupplierManager>//, IUIController
    {
        /*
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
        */

        // POST: Housekeeping/Product/Add
        [HttpPost]
        public ActionResult Add(FormCollection collection)
        {
            return Save(collection);
        }

        [HttpPost]
        public ActionResult Edit(FormCollection collection)
        {
            return Save(collection);
        }

        private ActionResult Save(FormCollection collection)
        {
            try
            {
                BusinessManager.SaveRecord(collection);

                return RedirectToAction("List");
            }
            catch
            {
                return View();
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Get()
        {
            if (!Request.IsAjaxRequest() || Request.Form.Count <= 0)
                throw new Exception("Ajax and Form fields required");

            object obj = null;
            string jsonStr = Request.Form[0].ToString();
            //BusinessManager.SaveRecord(null);

            //obj = BusinessManager.GetRecord(HttpUtility.HtmlDecode(jsonStr));
            obj = BusinessManager.GetRecord(jsonStr);

            InitView(EViewType.Edit);

            return Json(new { success = true, responseText = Newtonsoft.Json.JsonConvert.SerializeObject(obj) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {
            IEnumerable<object> list = BusinessManager.ListRecords();

            InitView(EViewType.List, "Suppliers");

            return View(list);
        }

        public ActionResult Search(object obj)
        {
            IEnumerable<object> list = BusinessManager.SearchRecords(obj);

            InitView(EViewType.List);

            return View(list);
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
            if (disposing) { }

            base.Dispose(disposing);
        }
    }
}