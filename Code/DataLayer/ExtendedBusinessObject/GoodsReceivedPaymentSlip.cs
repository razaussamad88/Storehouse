using System.Collections.Generic;

namespace DataLayer
{
    public partial class GoodsReceivedPaymentSlip : BaseExtended<GoodsReceivedPaymentSlip>
    {
        public virtual IEnumerable<vwGoodsReceivedPaymentSlip> vwGoodsReceivedPaymentSlip { get; set; }
        public virtual IEnumerable<vwGoodsReceivedPaymentSlipDetail> vwGoodsReceivedPaymentSlipDetail { get; set; }
    }
}
