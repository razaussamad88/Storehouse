using BusinessLayer.HousekeepingManager;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Housekeeping.Controllers
{
    public class ProductController : UIController<ProductManager>
    {
        // How to handle POST Request only methods
        /*
        // POST: Housekeeping/Product/Add
        [HttpPost]
        public ActionResult Add(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Housekeeping/Product/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Housekeeping/Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        */
        ///


        public ActionResult Add(object obj)
        {
            BusinessManager.SaveRecord(obj);

            InitView(EViewType.Add);

            return View();
        }

        public ActionResult Edit(object obj)
        {
            bool isUpdate = BusinessManager.EditRecord(obj);

            InitView(EViewType.Edit);

            return View();
        }

        public ActionResult List()
        {
            IEnumerable<object> list = BusinessManager.ListRecords();

            InitView(EViewType.List);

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
