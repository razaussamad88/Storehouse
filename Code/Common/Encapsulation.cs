using System;
using System.Collections.Generic;
using System.Linq;

namespace Common
{
    public interface IDemoData
    {
        IQueryable<object> GetData();
    }

    public class ComboItem
    {
        public int Id { get; set; }
        public string Code { get; set; }
    }

    public class DocumentStatus
    {
        public int DocID;
        public int EnmDocStatus = 0;
    }

    public class RecordPage
    {
        public IEnumerable<object> Records = null;
        public int PageIndex = 0;
        public int TotalRecord = 0;
    }

    public class PageButtons
    {
        public bool Add;

        /// <summary>
        /// this is for the entry of Parent-Child screens (i.e.: GRN, VO, VI, etc...)
        /// </summary>
        public bool Create;

        public bool Issue;
        public bool Return;
        public bool Receive;
        public bool Cancel;
        public bool Close;

        public string URL = String.Empty;
        public string MethodHandler = String.Empty;
    }

    public class SearchBox
    {
        public string DataField;
        public string FieldLabel;
    }

    public class MvcGridColumn
    {
        public MvcGridColumnType FieldType;
        public string HeaderText;
        public string FieldName;
    }

    public class GridColumn
    {
        public MvcGridColumnType FieldType;
        public Type ComboFieldSource;
        public string FieldName;
        public string HeaderText;
    }

    public class HtmlPageControl
    {
        public HtmlControlType FieldType;
        public string FieldName;
        public string HeaderText;
        public object Value;
        public Type DataSource;
        public bool IsBind = false;
        public EDocumentStatus DocStatus;
    }
}