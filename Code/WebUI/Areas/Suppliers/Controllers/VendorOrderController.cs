using BusinessLayer.Suppliers;
using Common;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class VendorOrderController : UIController<VendorOrderManager>, IDocumentPage
    {
        public ActionResult DoProcess()
        {
            JsonResult result = null;

            try
            {
                BusinessManager.PersistRecord(Request.Form[0], true);
                result = Json(new { success = true, redirect = ListAction(Request), responseText = "" });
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
                //result = Json(new { success = true, redirect = new Uri(Request.Url, Url.Content("List")).OriginalString, responseText = "" });
                result = Json(new { success = true, redirect = ListAction(Request), responseText = "" });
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
                BusinessManager.PersistRecord(Request.Form[0]);
                result = Json(new { success = true, redirect = ListAction(Request), responseText = "" });
            }
            catch (Exception ex)
            {
                result = Json(new { success = false, responseText = ex.Message });
            }

            return result;
        }

        public ActionResult List()
        {
            RecordPage page = new RecordPage();

            try
            {
                page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                BusinessManager.ListRecords(page);
                InitView(EViewType.List, "Vendor Orders", page.TotalRecord);
            }
            catch (Exception ex)
            { }

            return View(page.Records);
        }

        public ActionResult Search(object obj)
        {
            IEnumerable<object> list = null;

            try
            {
                BusinessManager.SearchRecords(obj);
                InitView(EViewType.List);
            }
            catch (Exception ex)
            { }

            return View(list);
        }

        public ActionResult Form(string key)
        {
            object obj = null;
            RecordPage page = new RecordPage();

            try
            {
                if (!String.IsNullOrEmpty(key))
                {
                    page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                    InitView(EViewType.Add, "Vendor Order Detail");
                    obj = BusinessManager.GetRecord(Int32.Parse(key), page);
                }
                else
                {
                    InitView(EViewType.Add, "Create Vendor Order");
                }
            }
            catch (Exception ex)
            { }

            return View(obj);
        }
    }
}
