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
            try
            {
                pageRecord.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);
                BusinessManager.ListRecords(pageRecord);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                InitView(EViewType.List);
            }

            return View(pageRecord.Records);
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
            int iKey = Convert.ToInt32(key);

            try
            {
                pageRecord.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);
                obj = BusinessManager.GetRecord(iKey, pageRecord);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                if (iKey == 0)
                    InitView(EViewType.Create);
                else
                    InitView(EViewType.Edit);
            }

            return View(obj);
        }
    }
}
