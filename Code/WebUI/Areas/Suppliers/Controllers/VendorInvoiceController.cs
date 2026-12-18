using BusinessLayer.Suppliers;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    //public class VendorInvoiceController : UIController<VendorInvoiceManager>, IUIController
    public class VendorInvoiceController : UIController<VendorInvoiceManager>//, IUIController
    {
        [HttpPost]
        public ActionResult Save(FormCollection collection)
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

            string jsonStr = Request.Form[0].ToString();
            object obj = BusinessManager.GetRecord(jsonStr);

            InitView(EViewType.Edit);

            return Json(new { success = true, responseText = Newtonsoft.Json.JsonConvert.SerializeObject(obj) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {
            IEnumerable<object> list = BusinessManager.ListRecords();

            InitView(EViewType.List, "Vendor Invoices");

            return View(list);
        }

        public ActionResult Form()
        {
            InitView(EViewType.Add, "Create Vendor Invoice");

            return View();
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
