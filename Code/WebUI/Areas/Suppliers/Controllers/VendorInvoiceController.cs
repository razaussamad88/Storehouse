using BusinessLayer.Suppliers;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class VendorInvoiceController : UIController<VendorInvoiceManager>
    {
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
