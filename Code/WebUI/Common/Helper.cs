
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System;
using GridMvc.Columns;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Helpers;
using System.Linq.Expressions;

namespace DejaVu.Common
{
    public class MvcGridHelper<T>
    {
        public static IGridColumn<T> GetColumn<TKey>(Expression<Func<T, TKey>> constraint,
            IGridColumnCollection<T> columns, MvcGridColumnType colType,
            string headerText = "", string jsonEncode = "", string hyperlinkText = "", bool checkboxValue = false)
        {
            IGridColumn<T> newCol = null;

            switch (colType)
            {
                case MvcGridColumnType.KeyField:
                    newCol = columns.Add(constraint, true);
                    break;

                case MvcGridColumnType.LinkField:
                    newCol = columns.Add(constraint).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(c =>
                            new MvcHtmlString("<a href='javascript:sendSubmissionForm(" + jsonEncode + ")'>" + hyperlinkText + "</a>").ToHtmlString()
                        //.RenderValueAs(c => new MvcHtmlString("<a href='javascript:sendSubmissionForm()'>" + +"</a>").ToHtmlString()
                        );
                    break;

                case MvcGridColumnType.TextField:
                    newCol = columns.Add(constraint).Titled(headerText);
                    break;

                case MvcGridColumnType.CheckField:
                    newCol = columns.Add(constraint).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(o =>
                            //new MvcHtmlString("<input type='checkbox' name='" + Convert.ToBoolean(o) + "' disabled />").ToHtmlString()
                            new MvcHtmlString("<input type='checkbox' name='" + checkboxValue + "' disabled />").ToHtmlString()
                        );
                    break;
            }

            return newCol;
        }

        public static IGridColumn<T> SetColumn<TKey>(Expression<Func<T, TKey>> constraint,
            IGridColumnCollection<T> columns, MvcGridColumnType colType,
            string headerText = "", string jsonEncode = "")
        {
            IGridColumn<T> newCol = null;

            switch (colType)
            {
                case MvcGridColumnType.KeyField:
                    newCol = columns.Add(constraint, true);
                    break;

                case MvcGridColumnType.LinkField:
                    newCol = columns.Add(constraint).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(c =>
                            new MvcHtmlString("<a href='javascript:sendSubmissionForm(" + jsonEncode + ")'>" + c.ToString() + "</a>").ToHtmlString()
                        //.RenderValueAs(c => new MvcHtmlString("<a href='javascript:sendSubmissionForm()'>" + +"</a>").ToHtmlString()
                        );
                    break;

                case MvcGridColumnType.TextField:
                    newCol = columns.Add(constraint).Titled(headerText);
                    break;

                case MvcGridColumnType.CheckField:
                    newCol = columns.Add(constraint).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(o =>
                            //new MvcHtmlString("<input type='checkbox' name='" + Convert.ToBoolean(o) + "' disabled />").ToHtmlString()
                            new MvcHtmlString("<input type='checkbox' name='" + o.ToString() + "' disabled />").ToHtmlString()
                        );
                    break;
            }

            return newCol;
        }
    }




    public abstract class Helper
    {
        public static string GetStr(string str)
        {
            return str;
        }

        public enum MvcGridColumnType { KeyField = 0, LinkField, TextField, CheckField }

        public static string GetColumn<T>(IGridColumnCollection<T> columns, object bindingObject, MvcGridColumnType colType,
            string headerText = "", string jsonEncode = "", string hyperlinkText = "")
            where T : class
        {
            switch (colType)
            {
                case MvcGridColumnType.KeyField:
                    columns.Add(c => bindingObject, true);
                    break;

                case MvcGridColumnType.LinkField:
                    columns.Add(c => bindingObject).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(c =>
                            new MvcHtmlString("<a href='javascript:sendSubmissionForm(" + jsonEncode + ")'>" + hyperlinkText + "</a>").ToHtmlString()
                        //.RenderValueAs(c => new MvcHtmlString("<a href='javascript:sendSubmissionForm()'>" + +"</a>").ToHtmlString()
                        );
                    break;

                case MvcGridColumnType.TextField:
                    columns.Add(c => bindingObject).Titled(headerText);
                    break;

                case MvcGridColumnType.CheckField:
                    columns.Add(c => bindingObject).Titled(headerText)
                        .Sanitized(false).Encoded(false)
                        .RenderValueAs(o =>
                        //.RenderValueAs(o => Html.CheckBox("checked", o.IsActive, new { @disabled = "disabled" }));
                            new MvcHtmlString("<input type='checkbox' name='" + Convert.ToBoolean(o) + "' disabled />").ToHtmlString()
                        );
                    break;
            }

            return "";
        }
    }
}