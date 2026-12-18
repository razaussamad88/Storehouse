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
            RecordPage page = new RecordPage();

            try
            {
                page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                BusinessManager.ListRecords(page);
                InitView(EViewType.List, PageTitle.GetPageTitle(_mCurrentModuleName));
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

        public ActionResult AddForm(string key)
        {
            object obj = null;
            RecordPage page = new RecordPage();

            try
            {
                page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                // it is GRN ID
                if (!String.IsNullOrEmpty(key))
                {
                    int iKey = Int32.Parse(key);
                    obj = BusinessManager.GetGRNRecord(iKey, page);
                }

                InitView(EViewType.Create, PageTitle.GetPageTitle(_mCurrentModuleName));

            }
            catch (Exception ex)
            { }

            return View(obj);
        }

        public ActionResult EditForm(string key)
        {
            object obj = null;
            RecordPage page = new RecordPage();

            try
            {
                page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                // it is GRN_ID                
                if (!String.IsNullOrEmpty(key))
                {
                    int iKey = Int32.Parse(key);
                    obj = BusinessManager.GetRecord(iKey, page);

                    InitView(EViewType.Edit, PageTitle.GetPageTitle(_mCurrentModuleName));
                }
            }
            catch (Exception ex)
            { }

            return View(obj);
        }
    }
}