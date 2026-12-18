using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DejaVu.Common
{
    public class BusinessModuleAttribute : Attribute
    {
        public BusinessModuleAttribute(string name)
        { this.Name = name; }

        public string Name { get; set; }
    }

    public enum EViewType { List, Edit, Add, None };

    public abstract class UIController<TBusinessManager> : Controller
        where TBusinessManager : class, new()
    {
        private string _mCurrentModuleName = String.Empty;
        private const string EMPTY_STRING = "";
        private static Dictionary<string, TBusinessManager> BusinessManagerList;
        private static object locker = new object();

        private string ModuleName
        {
            get { return this.GetType().Name.Replace("Controller", String.Empty); }
        }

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
            ViewBag.Title = _mCurrentModuleName = ModuleName;

            // ---- Raza Custom Grid Icon
            ViewBag.EDIT_ICON = "<a href='javascript:void(0)' title='Edit Record' style='display:block'><span class='grid-col-icon-edit' /></a>";
            ViewBag.DEL_ICON = "<a name='delete-record' href='javascript:void(0)' title='Delete Record' style='display:block'><span class='grid-col-icon-del' /></a>";
            ViewBag.GRID_SIZE = 8;
            // ---- Raza Custom Grid Icon

            if (BusinessManagerList == null)
                BusinessManagerList = new Dictionary<string, TBusinessManager>();

            CreateBusinessManager();
        }

        protected void InitView(EViewType viewType, string pageHeading = EMPTY_STRING)
        {
            ViewBag.PageHeading =
                (String.IsNullOrEmpty(pageHeading)) ? Enum.GetName(typeof(EViewType), viewType) + " " + _mCurrentModuleName : pageHeading;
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
