using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DejaVu.Common
{
    /*
    public interface IUIController
    {
        ActionResult Add(object obj);
        ActionResult Edit(object obj);
        ActionResult List();
        ActionResult Search(object obj);

        /// <summary>
        /// Document Issue to Supplier / Customer
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        ActionResult Issue(object obj);

        /// <summary>
        /// Document Submit to Inventory
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        ActionResult Submit(object obj);
    }*/

    public interface IUIController
    {
        [HttpPost]
        ActionResult Save(FormCollection collection);

        [AcceptVerbs(HttpVerbs.Post)]
        ActionResult Get();

        ActionResult List();

        ActionResult Search(object obj);

        /// <summary>
        /// Document Issue to Supplier / Customer
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        ActionResult Issue(object obj);

        /// <summary>
        /// Document Submit to Inventory
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        ActionResult Submit(object obj);
    }
}
