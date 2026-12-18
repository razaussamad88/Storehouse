using System.Collections.Generic;

namespace DataLayer
{
    public partial class GoodsReceiptNote : BaseExtended<GoodsReceiptNote>
    {
        public virtual IEnumerable<vwGoodsReceiptNote> vwGoodsReceiptNote { get; set; }
        public virtual IEnumerable<vwGoodsReceiptNoteDetail> vwGoodsReceiptNoteDetail { get; set; }
    }
}
