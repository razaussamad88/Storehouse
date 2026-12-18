using BusinessLayer.HousekeepingManager;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Housekeeping.Controllers
{
    public class ProductController : UIController<ProductManager>, IUIController
    {
        //public ActionResult Save(FormCollection collection)
        public ActionResult Save()
        {
            try
            {
                //BusinessManager.SaveRecord(collection);
                BusinessManager.SaveRecord(Request.Form, false);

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
            jsonStr = String.Format("{{ \"PK_ProductID\" : {0}}}", jsonStr);

            obj = BusinessManager.GetRecord(jsonStr);

            InitView(EViewType.Edit);

            return Json(new { success = true, responseText = Newtonsoft.Json.JsonConvert.SerializeObject(obj) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {
            IEnumerable<object> list = BusinessManager.ListRecords();

            InitView(EViewType.List, "Products");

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
