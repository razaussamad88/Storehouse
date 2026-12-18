using DataLayer;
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

        public static object GetUser(string username)
        {
            return BusinessLayer.DirectAccess.GetUser(username);
        }
    }

    public class UserHelper
    {
        public static int getVal { get; }

        public static object GetUser(string username)
        {
            return BusinessLayer.DirectAccess.GetUser(username);
        }
    }

    public static class Temp
    {
        public static void SampleJSON()
        {
            //expected data
            //VendorOrder vo = new VendorOrder() { Code = "VO-001", FK_SupplierID = 1, FK_IssueBy = 1, PK_VendorOrderID = 1 };
            VendorOrder vo = new VendorOrder() { Code = "", FK_SupplierID = 1, FK_IssueBy = 1, PK_VendorOrderID = 0, IssueDate = DateTime.Now };
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 1, Quantity = 100 });
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 2, Quantity = 200 });
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 3, Quantity = 200 });

            var serObj = Newtonsoft.Json.JsonConvert.SerializeObject(vo);
            var derObj = Newtonsoft.Json.JsonConvert.DeserializeObject(serObj, typeof(VendorOrder));
            var derObj2 = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorOrder>(serObj);
        }
    }
}
