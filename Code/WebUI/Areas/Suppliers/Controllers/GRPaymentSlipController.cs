using BusinessLayer.Suppliers;
using Common;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class GRPaymentSlipController : UIController<GRPaymentSlipManager>, IDocumentPageWithChild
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

        public ActionResult AddForm(string key)
        {
            object obj = null;

            try
            {
                int iKey = Convert.ToInt32(key);
                pageRecord.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                obj = BusinessManager.GetGRNRecord(iKey, pageRecord);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                InitView(EViewType.Create);
            }

            return View(obj);
        }

        public ActionResult EditForm(string key)
        {
            object obj = null;

            try
            {
                int iKey = Convert.ToInt32(key);
                pageRecord.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                obj = BusinessManager.GetRecord(iKey, pageRecord);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                InitView(EViewType.Edit);
            }

            return View(obj);
        }
    }
}