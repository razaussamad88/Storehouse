using BusinessLayer.HousekeepingManager;
using Common;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Housekeeping.Controllers
{
    public class SupplierController : UIController<SupplierManager>, IModalPage
    {
        public ActionResult Save()
        {
            try
            {
                BusinessManager.SaveRecord(Request.Form, false);
            }
            catch
            {

            }

            return RedirectToAction("List");
        }

        public ActionResult Get()
        {
            object obj = null;

            try
            {
                string jsonStr = Request.Form[0].ToString();
                jsonStr = String.Format("{{ \"PK_SupplierID\" : {0}}}", jsonStr);

                obj = BusinessManager.GetRecord(jsonStr);
                InitView(EViewType.Edit);
            }
            catch (Exception ex)
            { }

            return Json(new { success = true, responseText = Newtonsoft.Json.JsonConvert.SerializeObject(obj) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {
            IEnumerable<object> list = null;

            try
            {
                list = BusinessManager.ListRecords();
                InitView(EViewType.List, "Suppliers");
            }
            catch (Exception ex)
            {

            }

            return View(list);
        }

        public ActionResult Search(object obj)
        {
            IEnumerable<object> list = null;

            try
            {
                list = BusinessManager.SearchRecords(obj);
                InitView(EViewType.List);
            }
            catch (Exception ex)
            {

            }

            return View(list);
        }
    }
}