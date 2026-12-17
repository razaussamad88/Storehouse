using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DejaVu.Controllers
{
    public class BusinessModuleAttribute : Attribute
    {
        public BusinessModuleAttribute(string name)
        { this.Name = name; }

        public string Name { get; set; }
    }

    public interface IBaseViewController
    {
        ActionResult Add();
        ActionResult Edit();
        ActionResult List();
    }



    public abstract class BaseViewController<TEntity> : Controller
        where TEntity : class, new()
    {
        private enum EViewType { List, Edit, Add };
        private string _mCurrentModuleName = String.Empty;
        private const string EMPTY_STRING = "";
        private static Dictionary<string, TEntity> ModuleManagerList;

        private string ModuleName
        {
            get { return this.GetType().Name.Replace("Controller", String.Empty); }
        }

        private void CreateManager()
        {
            if (!ModuleManagerList.ContainsKey(_mCurrentModuleName))
                ModuleManagerList.Add(_mCurrentModuleName, new TEntity());
        }

        protected BaseViewController()
        {
            ViewBag.Title = _mCurrentModuleName = ModuleName;

            if (ModuleManagerList == null)
                ModuleManagerList = new Dictionary<string, TEntity>();

            CreateManager();
        }

        protected TEntity ModuleManager
        {
            get
            {
                return ModuleManagerList[_mCurrentModuleName];
            }
        }

        protected virtual ActionResult Add(string pageHeading = EMPTY_STRING)
        {
            return BaseView(EViewType.Add, pageHeading);
        }

        protected virtual ActionResult Edit(string pageHeading = EMPTY_STRING)
        {
            return BaseView(EViewType.Edit, pageHeading);
        }

        protected virtual ActionResult List(string pageHeading = EMPTY_STRING)
        {
            return BaseView(EViewType.List, pageHeading);
        }

        private ActionResult BaseView(EViewType viewType, string pageHeading)
        {
            ViewBag.PageHeading =
                (String.IsNullOrEmpty(pageHeading)) ? Enum.GetName(typeof(EViewType), viewType) + " " + _mCurrentModuleName : pageHeading;

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}
