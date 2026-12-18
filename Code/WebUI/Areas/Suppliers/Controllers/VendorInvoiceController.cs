using BusinessLayer.Suppliers;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class VendorInvoiceController : UIController<VendorInvoiceManager>, IUIController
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

        #region UI Controller Intereface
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
            IEnumerable<object> list = BusinessManager.ListRecords();

            InitView(EViewType.List, "Vendor Invoices");

            return View(list);
        }

        public ActionResult Search(object obj)
        {
            IEnumerable<object> list = BusinessManager.SearchRecords(obj);

            InitView(EViewType.List);

            return View(list);
        }
        #endregion

        public ActionResult AddForm(string key)
        {
            object obj = null;
            //key = "4";

            // it is VENDOR_ORDER_ID
            if (!String.IsNullOrEmpty(key))
            {
                int iKey = Int32.Parse(key);
                obj = BusinessManager.GetVORecord(iKey);

                InitView(EViewType.Add, "Create Vendor Invoice");
            }

            return View(obj);
        }

        public ActionResult EditForm(string key)
        {
            object obj = null;

            // it is VENDOR_INVOICE_ID                
            if (!String.IsNullOrEmpty(key))
            {
                int iKey = Int32.Parse(key);
                obj = BusinessManager.GetRecord(iKey);

                InitView(EViewType.Add, "Vendor Invoice Detail");
            }

            return View(obj);
        }
    }
}
