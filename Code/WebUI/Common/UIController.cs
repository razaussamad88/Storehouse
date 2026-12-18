using BusinessLayer;
using Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using BusinessLayer.Suppliers;
using Common;
using DejaVu.Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web;

namespace DejaVu.Common
{
    public abstract class UIController : Controller
    {
        protected const string EMPTY_STRING = "";
        protected string _mCurrentModuleName = String.Empty;

        private string ModuleName
        {
            get { return this.GetType().Name.Replace("Controller", String.Empty); }
        }

        protected UIController()
        {
            ViewBag.Title = _mCurrentModuleName = ModuleName;

            // ---- Raza Custom Grid Icon
            ViewBag.EDIT_ICON = "<a href='javascript:void(0)' title='Edit Record' style='display:block'><span class='grid-col-icon-edit' /></a>";
            ViewBag.DEL_ICON = "<a name='delete-record' href='javascript:void(0)' title='Delete Record' style='display:block'><span class='grid-col-icon-del' /></a>";
            // ---- Raza Custom Grid Icon
        }

        protected static string ListAction(HttpRequestBase request)
        {
            return new Uri(request.Url, "List").OriginalString;
        }

        protected void InitView(EViewType viewType = EViewType.Custom, string pageHeading = EMPTY_STRING, int pageCount = 0)
        {
            if (viewType == EViewType.List)
            {
                ViewBag.PAGE_COUNT = pageCount;
            }

            string title = String.Empty;

            switch (viewType)
            {
                case EViewType.Add:
                case EViewType.Create:
                    title = Enum.GetName(typeof(EViewType), viewType) + " " + pageHeading;
                    break;
                case EViewType.Edit:
                case EViewType.List:
                case EViewType.Custom:
                    title = pageHeading;
                    break;
            }

            //ViewBag.PageHeading =
            //    (String.IsNullOrEmpty(pageHeading)) ? Enum.GetName(typeof(EViewType), viewType) + " " + _mCurrentModuleName : pageHeading;

            ViewBag.PageHeading = title;
        }
    }

    public abstract class UIController<TBusinessManager> : UIController
        where TBusinessManager : class, new()
    {
        private static object locker = new object();
        private static Dictionary<string, TBusinessManager> BusinessManagerList;

        protected TBusinessManager BusinessManager
        {
            get
            {
                return BusinessManagerList[_mCurrentModuleName];
            }
        }

        private void CreateBusinessManager()
        {
            lock (locker)
            {
                if (!BusinessManagerList.ContainsKey(_mCurrentModuleName))
                    BusinessManagerList.Add(_mCurrentModuleName, new TBusinessManager());
            }
        }

        protected UIController()
        {
            if (BusinessManagerList == null)
                BusinessManagerList = new Dictionary<string, TBusinessManager>();

            CreateBusinessManager();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                //this.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
