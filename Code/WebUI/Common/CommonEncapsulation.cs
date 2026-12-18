using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GridMvc;
using GridMvc.Filtering;
using GridMvc.Sorting;

namespace DejaVu.Common
{
    public class PageButtons
    {
        public bool Add;

        /// <summary>
        /// this is for the entry of Parent-Child screens (i.e.: GRN, VO, VI, etc...)
        /// </summary>
        public bool Create;

        public bool Issue;
        public bool Return;
        public bool Cancel;
        public bool Close;

        public string URL = String.Empty;
    }

    public class SearchBox
    {
        public string DataField;
        public string FieldLabel;
    }

    //public enum MvcGridColumnType { KeyField = 0, LinkField, TextField, CheckField }
    public class MvcGridColumn
    {
        public MvcGridColumnType FieldType;
        public string HeaderText;
        public string FieldName;
    }

    public class GridColumn
    {
        public MvcGridColumnType FieldType;
        //public ECodeType ComboFieldSource;
        public Type ComboFieldSource;
        public string FieldName;
        public string HeaderText;
    }
}