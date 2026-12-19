using Common;
using DataLayer;
using System;
using System.Collections.Generic;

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

        //public static decimal? GetNullableValue(string val)
        //{
        //    decimal tmpvalue = 0;
        //    return Decimal.TryParse(val, out tmpvalue) ? tmpvalue : (decimal?)null;
        //}

        //public static object GetUser(string username)
        //{
        //    return BusinessLayer.DirectAccess.GetUser(username);
        //}

        public static object SetKeys<T>(T refObj)
        {
            string objType = refObj.GetType().Name;
            object retVal = null;

            switch (objType)
            {
                case "VendorOrder":
                    VendorOrder vo = refObj as VendorOrder;

                    if (vo.PK_VendorOrderID == 0)
                        vo.Code = CodeGenerator.GetCode(ECodeType.VendorOrder);
                    retVal = vo;
                    break;

                case "VendorInvoice":
                    VendorInvoice vi = refObj as VendorInvoice;

                    if (vi.PK_VendorInvoiceID == 0)
                        vi.Code = CodeGenerator.GetCode(ECodeType.VendorInvoice);
                    retVal = vi;
                    break;

                case "GoodsReceiptNote":
                    GoodsReceiptNote grn = refObj as GoodsReceiptNote;

                    if (grn.PK_GoodsReceiptNoteID == 0)
                        grn.Code = CodeGenerator.GetCode(ECodeType.GoodsReceiptNote);
                    retVal = grn;
                    break;

                case "GoodsReceivedPaymentSlip":
                    GoodsReceivedPaymentSlip grps = refObj as GoodsReceivedPaymentSlip;

                    if (grps.PK_GoodsReceivedPaymentSlipID == 0)
                        grps.Code = CodeGenerator.GetCode(ECodeType.GoodsReceivedPaymentSlip);
                    retVal = grps;
                    break;

                case "BuyingLot":
                    BuyingLot lot = refObj as BuyingLot;

                    if (lot.PK_BuyingLotID == 0)
                        lot.LotNumber = CodeGenerator.GetCode(ECodeType.Inventory);
                    retVal = lot;
                    break;
            }

            return retVal;
        }
    }

    public static class Temp
    {
        public static void SampleJSON()
        {
            //expected data
            //VendorOrder vo = new VendorOrder() { Code = "VO-001", FK_SupplierID = 1, FK_IssueBy = 1, PK_VendorOrderID = 1 };
            /*
            VendorOrder vo = new VendorOrder() { Code = "", FK_SupplierID = 1, FK_IssueBy = 1, PK_VendorOrderID = 0, IssueDate = DateTime.Now };
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 1, Quantity = 100 });
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 2, Quantity = 200 });
            vo.VendorOrderDetail.Add(new VendorOrderDetail() { FK_VendorOrderID = 0, FK_ProductID = 3, Quantity = 200 });
                                                                                                                         */

            //VendorInvoice vo = new VendorInvoice() { Code = "", FK_SupplierID = 1, FK_ReceivedBy = 1, FK_VendorOrderID = 0, ReceivedDate = DateTime.Now };
            //vo.VendorInvoiceDetail.Add(new VendorInvoiceDetail() { FK_VendorInvoiceID = 0, FK_ProductID = 1, Price = 100 });
            //vo.VendorInvoiceDetail.Add(new VendorInvoiceDetail() { FK_VendorInvoiceID = 0, FK_ProductID = 2, Price = 200 });
            //vo.VendorInvoiceDetail.Add(new VendorInvoiceDetail() { FK_VendorInvoiceID = 0, FK_ProductID = 3, Price = 200 });

            List<Common.DocumentStatus> vo = new List<Common.DocumentStatus>();
            vo.Add(new Common.DocumentStatus() { DocID = 1, EnmDocStatus = 2 });
            vo.Add(new Common.DocumentStatus() { DocID = 3, EnmDocStatus = 2 });

            var serObj = Newtonsoft.Json.JsonConvert.SerializeObject(vo);
            var derObj = Newtonsoft.Json.JsonConvert.DeserializeObject(serObj, typeof(VendorInvoice));
            var derObj2 = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorInvoice>(serObj);
        }
    }
}
