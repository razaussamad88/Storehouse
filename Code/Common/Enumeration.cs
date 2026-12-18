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
        public const int DEFAULT_PAGE_SIZE = 8;
    }

    public class Enumerations
    {
        /// <summary>
        /// This enum list is according to Database Table entry of Enumeration
        /// </summary>
        public enum EDocumentStatus
        {
            // must be in similar order with database
            None = 0,
            Saved = 1,
            Issued,
            Cancelled,
            Returned,
            Closed,
            Completed,
            Received
        }
    }

    public enum EnumerationComboList
    {
        DocumentStatus = 1
    }
}
