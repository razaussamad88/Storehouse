using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DejaVu.Common
{
    public interface IDocumentPageWithChild
    {
        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult Save();

        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult AddForm(string key);

        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult EditForm(string key);

        ActionResult List();

        ActionResult Search(object obj);

        ActionResult DoProcess();

        ActionResult UpdateStatus();
    }

    public interface IDocumentPage
    {
        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult Save();

        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult Form(string key);

        ActionResult List();

        ActionResult Search(object obj);

        ActionResult DoProcess();

        ActionResult UpdateStatus();
    }
}
