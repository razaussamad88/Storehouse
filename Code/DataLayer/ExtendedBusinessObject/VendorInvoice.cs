using System;
using System.Collections.Generic;

namespace DataLayer
{
    public partial class VendorInvoice
    {
        public virtual IEnumerable<vwVendorInvoice> vwVendorInvoice { get; set; }
        public virtual IEnumerable<vwVendorInvoiceDetail> vwVendorInvoiceDetail { get; set; }
    }
}
