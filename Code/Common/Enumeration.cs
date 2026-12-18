using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public enum ECodeType
    {
        Product = 0, Supplier, VendorOrder, VendorInvoice, GRN, PurchaseReturn, VendorPaymentSlip, PurchaseReturnPaymentSlip
    };

    public enum MvcGridColumnType { KeyField = 0, LinkField, TextField, CheckField, ComboField }

    public class Global
    {
        public const int DEFAULT_PAGE_SIZE = 10;
    }

    public enum EnumerationList
    {
        DocumentStatus = 1
    }
}
