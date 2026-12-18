using System;
using System.Collections.Generic;

namespace DataLayer
{
    public partial class VendorOrder
    {
        public virtual IEnumerable<vwVendorOrderDetail> vwVendorOrderDetail { get; set; }
        public virtual IEnumerable<vwVendorOrder> vwVendorOrder { get; set; }
    }
}
