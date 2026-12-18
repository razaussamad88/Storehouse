using BusinessLayer.Suppliers;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class VendorOrderController : UIController<VendorOrderManager>, IUIController
    {
        public ActionResult DoProcess()
        {
            JsonResult result = null;

            try
            {
                BusinessManager.ProcessDocument(Request.Form[0]);
                result = Json(new { success = true, responseText = "" });
            }
            catch (Exception ex)
            {
                result = Json(new { success = false, responseText = ex.Message });
            }

            return result;
        }

        public ActionResult UpdateStatus()
        {
            JsonResult result = null;

            try
            {
                BusinessManager.UpdateStatus(Request.Form[0]);
                result = Json(new { success = true, responseText = "" });
            }
            catch (Exception ex)
            {
                result = Json(new { success = false, responseText = ex.Message });
            }

            return result;
        }
        public ActionResult Save()
        {
            JsonResult result = null;

            try
            {
                BusinessManager.SaveRecord(Request.Form[0], true);
                result = Json(new { success = true, responseText = "" });
            }
            catch (Exception ex)
            {
                result = Json(new { success = false, responseText = ex.Message });
            }

            return result;
        }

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
            int pageIndex = 0;

            if (Request["grid-page"] != null)
                pageIndex = Int32.Parse(Request["grid-page"]);

            IEnumerable <object> list = BusinessManager.ListRecords();

            InitView(EViewType.List, "Vendor Orders");

            return View(list);
        }

        public ActionResult Form(string key)
        {
            object obj = null;

            if (!String.IsNullOrEmpty(key))
            {
                InitView(EViewType.Add, "Vendor Order Detail");
                obj = BusinessManager.GetRecord(Int32.Parse(key));
            }
            else
            {
                InitView(EViewType.Add, "Create Vendor Order");
            }

            return View(obj);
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
