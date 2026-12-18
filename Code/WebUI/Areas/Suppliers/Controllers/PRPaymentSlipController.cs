using BusinessLayer.Suppliers;
using Common;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace DejaVu.Areas.Suppliers.Controllers
{
    public class PRPaymentSlipController : UIController
    {
        public ActionResult List()
        {
            RecordPage page = new RecordPage();

            try
            {
                page.PageIndex = WebAppHelper.GetPageIndex(Request[Global.DEFAULT_GRID_PAGE_PARAM]);

                //BusinessManager.ListRecords(page);
                InitView(EViewType.List, "Purchase Return Payment Slip");
            }
            catch (Exception ex)
            { }

            return View(page.Records);
        }
    }
}
