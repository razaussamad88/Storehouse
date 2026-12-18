using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public static class Helper
    {
        public static T GetEntity<T>(object obj)
            where T : class
        {
            if (!(obj is T))
                throw new Exception(Type.GetTypeCode(typeof(T)).GetType().Name + " type record required in parameter.");

            return obj as T;
        }

        public static decimal? GetNullableValue(string val)
        {
            decimal tmpvalue = 0;
            return Decimal.TryParse(val, out tmpvalue) ? tmpvalue : (decimal?)null;
        }
    }
}
