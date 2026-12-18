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
        public static IEnumerable<object> GetComboList(Type objType)
        {
            var tmpObj = Activator.CreateInstance(objType);

            return DataLayer.ComboHelper.GetComboList(tmpObj.GetType().Name);
        }

        public static IEnumerable<object> GetEnumCombo(int enumId)
        {
            return DataLayer.ComboHelper.GetEnumCombo(enumId);
        }

        public static object GetUser(string username)
        {
            return DataLayer.User.GetUser(username);
        }
    }
}