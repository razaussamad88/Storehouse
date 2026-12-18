using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Grid.Mvc.Demo.Models;
using Grid.Mvc.Ajax.GridExtensions;

namespace DejaVu.Controllers
{
    public class HomeController : Controller
    {
        public static int PageSize = 10;

        // GET: Home
        public ActionResult Index()
        {
            Session["User"] = "System";

            return View();
        }

        // -- testing
        //[HttpPost]
        public ActionResult GetSuppliers(int? pagenum)
        {
            try
            {
                bool tmp = Request.IsAjaxRequest();

                if (Request["page"] != null)
                    pagenum = Convert.ToInt32(Request["page"]);
                else
                    pagenum = 1;

                IEnumerable<mySupplier> list = GetSupplier((int)pagenum);

                return PartialView("_GridCtrl", list);

                /*return */
                //return Json(Newtonsoft.Json.JsonConvert.SerializeObject(list));
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        private static IEnumerable<mySupplier> GetSupplier(int pageNum)
        {
            int x = 100;
            int pageSize = 10,
                curFetchSize = pageSize * pageNum,
                cur = Math.Abs(curFetchSize - pageSize);

            List<mySupplier> list = new List<mySupplier>();

            for (int i = cur + 1; i <= curFetchSize; i++)
            {
                list.Add(new mySupplier() { PK_SupplierID = i, Code = "S-00" + i.ToString(), Name = "Ali" });
            }

            return list;
        }
    }


    public class mySupplier
    {

        public int PK_SupplierID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}