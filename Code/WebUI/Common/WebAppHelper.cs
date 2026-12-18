
using Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;

namespace DejaVu.Common
{
    public abstract class WebAppHelper
    {
        public static int GetPageIndex(object gridPage)
        {
            int index = 0;

            if (gridPage != null)
            {
                index = Convert.ToInt32(gridPage) - 1;
            }

            return index;
        }

        public static string GetLinkColumn(string code, string jsMethod)
        {
            string tmp = MvcHtmlString.Create(String.Format("<a href='javascript:{0}'>{1}</a>", jsMethod, code)).ToHtmlString();
            return tmp;
        }

        /// <summary>
        /// Render Column for Mvc.Grid
        /// </summary>
        /// <param name="code"></param>
        /// <param name="pageUrl"></param>
        /// <returns></returns>
        public static string GetChildLink(string code, string pageUrl)
        {
            string tmp = MvcHtmlString.Create(String.Format("<a href='{0}'>{1}</a>", pageUrl, code)).ToHtmlString();
            return tmp;
        }

        public static string GetChildLink(string code, string jsMethod, string param)
        {
            string tmp = MvcHtmlString.Create(String.Format("<a href='javascript:{0}({1})'>{2}</a>", jsMethod, param, code)).ToHtmlString();

            return tmp;
        }

        /// <summary>
        /// Render combo column for Form Editor Panel, with source type
        /// </summary>
        /// <param name="column"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static MvcHtmlString GetGridColumn(GridColumn column, Type obj)
        {
            MvcHtmlString htmlCtrl = null;

            switch (column.FieldType)
            {
                case MvcGridColumnType.ComboField:
                    dynamic items = BusinessLayer.DirectAccess.GetDataCombo(obj);

                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("<select name='{0}' class='form-control'>", column.FieldName);
                    sb.Append("<option disabled selected>- Select -</option>");

                    foreach (var item in items)
                    {
                        sb.AppendFormat("<option value='{0}'>{1}</option>", item.Id, item.Code);
                    }

                    sb.Append("</select>");

                    htmlCtrl = MvcHtmlString.Create(sb.ToString());
                    break;
            }

            return htmlCtrl;
        }

        /// <summary>
        /// Render any column for Form Editor Panel
        /// </summary>
        /// <param name="column"></param>
        /// <returns></returns>
        public static MvcHtmlString GetGridColumn(GridColumn column)
        {
            MvcHtmlString htmlCtrl = null;

            switch (column.FieldType)
            {
                case MvcGridColumnType.TextField:
                    htmlCtrl = MvcHtmlString.Create(String.Format("<input type='text' class='form-control' name='{0}' />", column.FieldName));
                    break;

                case MvcGridColumnType.CheckField:
                    htmlCtrl = MvcHtmlString.Create(String.Format("<input type='check' class='form-control' name='{0}' />", column.FieldName));
                    break;

                case MvcGridColumnType.KeyField:
                    htmlCtrl = MvcHtmlString.Create(String.Format("<input type='hidden' name='{0}' style='display:none' />", column.FieldName));
                    break;
            }

            return htmlCtrl;
        }

        public static object GetDataComboText(Type columnDataEntityType, object selectedValue)
        {
            IEnumerable<object> tmp = BusinessLayer.DirectAccess.GetDataCombo(columnDataEntityType, Enumerations.EDocumentStatus.None, selectedValue);
            object retVal = String.Empty;

            if (tmp != null)
            {
                List<ComboItem> itm = (tmp as List<ComboItem>);
                //retVal = itm.Count > 0 ? itm[0].Code : "No Record!";
                retVal = itm.Count > 0 ? itm[0].Code : " ";
            }

            return retVal;
        }

        public static IEnumerable<SelectListItem> GetDataCombo(Type columnDataEntityType, Enumerations.EDocumentStatus docStatus = Enumerations.EDocumentStatus.None, object selectedValue = null)
        {
            dynamic items = BusinessLayer.DirectAccess.GetDataCombo(columnDataEntityType, docStatus);
            List<SelectListItem> list = new List<SelectListItem>();

            list.Add(new SelectListItem() { Value = "0", Text = "- Select -", Disabled = true, Selected = true });

            foreach (var item in items)
            {
                list.Add(new SelectListItem() { Value = Convert.ToString(item.Id), Text = Convert.ToString(item.Code), Selected = (selectedValue != null && selectedValue.Equals(item.Id)) });
            }

            return list;
        }

        public static string GetEnumComboText(int enumId)
        {
            IEnumerable<object> tmp = BusinessLayer.DirectAccess.GetEnumCombo(enumId);
            string retVal = String.Empty;

            if (tmp != null)
            {
                List<ComboItem> itm = (tmp as List<ComboItem>);
                //retVal = itm.Count > 0 ? itm[0].Code : "No Record!";
                retVal = itm.Count > 0 ? itm[0].Code : " ";
            }

            return retVal;
        }

        public static IEnumerable<SelectListItem> GetEnumCombo(EnumerationComboList enumList, int enumId = -1)
        {
            dynamic items = BusinessLayer.DirectAccess.GetEnumCombo((int)enumList);
            List<SelectListItem> list = new List<SelectListItem>();

            list.Add(new SelectListItem() { Value = "0", Text = "- Creating -", Disabled = true, Selected = true });

            foreach (var item in items)
            {
                list.Add(new SelectListItem() { Value = Convert.ToString(item.Id), Text = Convert.ToString(item.Code), Selected = (enumId != -1 && enumId == item.Id) });
            }

            return list;
        }
    }
}