using System;
using System.Collections.Generic;

namespace DataLayer
{
    public interface IAccountLedger
    {
        decimal LedgerAmount { get; }
    }

    public interface IInventoryLot
    {
        int LotQuantity { get; }
        int LotProduct { get; }
        int TradeDocID { get; }
    }

    public partial class GoodsReceiptNote : BaseExtended<GoodsReceiptNote>, IAccountLedger, IInventoryLot
    {
        public decimal LedgerAmount
        {
            get { return Amount; }
        }

        public int LotProduct
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public int LotQuantity
        {
            // this will be GRN Quantity {GRN table is incomplete}
            get { return 0; }
        }

        public int TradeDocID
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public virtual IEnumerable<vwGoodsReceiptNote> vwGoodsReceiptNote { get; set; }
        public virtual IEnumerable<vwGoodsReceiptNoteDetail> vwGoodsReceiptNoteDetail { get; set; }
    }
}
