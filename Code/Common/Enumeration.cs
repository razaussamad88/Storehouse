using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public enum EViewType { List, Edit, Add, Create, Custom };

    public enum ECodeType
    {
        Product = 0, Supplier, VendorOrder, VendorInvoice, GoodsReceiptNote, PurchaseReturn,
        GoodsReceivedPaymentSlip, PurchaseReturnPaymentSlip
    };

    public enum MvcGridColumnType { KeyField = 0, LinkField, TextField, CheckField, ComboField }
    public enum HtmlControlType { EnumField = 0, LinkField, TextField, CheckField, ComboField }

    public class Global
    {
        public const int DEFAULT_PAGE_SIZE = 8;
        public const string DEFAULT_GRID_PAGE_PARAM = "grid-page";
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

    public class PageTitle
    {
        public const string Supplier = "Supplier";
        public const string Product = "Product";
        public const string Price = "Price";

        public const string Lot = "Lot Information";

        public const string GRN = "Goods Receipt Notes";
        public const string GRN_Detail = "Goods Receipt Note Detail";
        public const string GRPaymentSlip = "Goods Received Payment Slip";
        public const string PR = "Purchase Return";
        public const string PRPaymentSlip = "Purchase Return Payment Slip";
        public const string VendorInvoice = "Vendor Invoices";
        public const string VendorInvoice_Detail = "Vendor Invoice Detail";
        public const string VendorOrder = "Vendor Orders";
        public const string VendorOrder_Detail = "Vendor Order Detail";

        public const string GeneralLedger = "General Ledger";
        public const string Payables = "Account Payables";
        public const string Receivables = "Account Receivables";

        public static string GetPageTitle(string moduleName)
        {                                                                                         
            string retValue = Util.ConstantList[moduleName.ToUpper()];

            return retValue;
        }
    }
}
