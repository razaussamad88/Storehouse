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
    public partial class HomeController : Controller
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
                var ajaxGridFactory = new Grid.Mvc.Ajax.GridExtensions.AjaxGridFactory();
                //var grid = ajaxGridFactory.CreateAjaxGrid(LoadPersons(1).AsQueryable(), 1, false);
                //return Json(new { Html = grid.ToJson("_AjaxGridCtrl", this) }, JsonRequestBehavior.AllowGet);

                var grid = LoadPersons(1);
                //return View(grid);
                return View();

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

    public partial class HomeController : Controller
    {
        public JsonResult Persons()
        {
            var vm = new List<Person>()
            {
                new Person() { FirstName = "John", LastName = "Doe" }
            }
            .AsQueryable();

            var ajaxGridFactory = new Grid.Mvc.Ajax.GridExtensions.AjaxGridFactory();
            var grid = ajaxGridFactory.CreateAjaxGrid(vm, 1, true);

            return Json(new { Html = grid.ToJson("_AjaxGridCtrl", this) }, JsonRequestBehavior.AllowGet);
            //return Json(new { grid }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PersonsPaged(int page)
        {
            var vm = new List<Person>()
            {
                new Person() { FirstName = "John", LastName = "Doe" }
            }
            .AsQueryable();

            var ajaxGridFactory = new Grid.Mvc.Ajax.GridExtensions.AjaxGridFactory();
            var grid = ajaxGridFactory.CreateAjaxGrid(vm, page, true);

            return Json(new { Html = grid.ToJson("GetSuppliers", this), grid.HasItems }, JsonRequestBehavior.AllowGet);
        }

        private static IEnumerable<Person> LoadPersons(int pageNum)
        {
            int x = 100;
            int pageSize = 10,
                curFetchSize = pageSize * pageNum,
                cur = Math.Abs(curFetchSize - pageSize);

            List<Person> list = new List<Person>();

            for (int i = cur + 1; i <= curFetchSize; i++)
            {
                list.Add(new Person() { FirstName = "S-00" + i.ToString(), LastName = "Ali" });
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

    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

}