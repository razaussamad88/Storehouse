using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BusinessLayer
{
    public abstract class DirectAccess
    {
        public static IEnumerable<ComboItem> GetDataCombo(Type objType, EDocumentStatus docStatus = EDocumentStatus.None, object selectedValue = null)
        {
            return RepositoryManager.GetDataCombo(objType.Name, docStatus, selectedValue);
        }

        public static IEnumerable<ComboItem> GetEnumCombo(int enumId)
        {
            return RepositoryManager.GetEnumCombo(enumId);
        }
    }
}