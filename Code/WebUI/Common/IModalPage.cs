using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DejaVu.Common
{          
    public interface IModalPage
    {
        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult Save();

        [AcceptVerbs(HttpVerbs.Post)]
        [AjaxOnly]
        ActionResult Get();

        ActionResult List();

        ActionResult Search(object obj);
    }
}
