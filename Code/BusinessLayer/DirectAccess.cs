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
        public static IEnumerable<object> GetDataCombo(Type objType, Enumerations.EDocumentStatus docStatus = Enumerations.EDocumentStatus.None, object selectedValue = null)
        {
            return RepositoryManager.GetDataCombo(objType.Name, docStatus, selectedValue);
        }

        public static IEnumerable<object> GetEnumCombo(int enumId)
        {
            return RepositoryManager.GetEnumCombo(enumId);
        }
    }
}