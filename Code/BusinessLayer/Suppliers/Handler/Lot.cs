using System;
using Common;
using DataLayer;

namespace BusinessLayer.Suppliers.Handler
{
    public interface ILotHandler<T>
    {
        bool LotIn(T record);
        bool LotOut(T record);
    }

    public abstract partial class LotHandler
    {
        public static THandler CreateHandler<THandler>()
            where THandler : new()
        {
            return new THandler();
        }
    }

    public class BuyingLotHandler : BusinessManager, ILotHandler<IInventoryLot>
    {
        /*
        public bool LotIn(IInventoryLot record)
        {
            BuyingLot rec = new BuyingLot();
            rec.FK_VendorOrderID = record.LedgerAmount;
            rec.FK_RefTradeDocCode = record.TradeDocID;

            Helper.SetKeys(rec);
            RecordIdentity(rec);

            rec.TransactionDate = rec.CreatedOn;

            return RepositoryManager<BuyingLot>.SaveRecord(rec);
        }

        public bool LotOut(IInventoryLot record)
        {
            BuyingLot rec = new BuyingLot();
            rec.FK_VendorOrderID = record.TradeDocID;
            rec.FK_RefTradeDocCode = record.TradeDocID;

            Helper.SetKeys(rec);
            RecordIdentity(rec);

            rec.CreatedOn = rec.CreatedOn;

            return RepositoryManager<BuyingLot>.SaveRecord(rec);
        }
        */

        public bool LotIn(IInventoryLot record)
        {
            throw new NotImplementedException();
        }

        public bool LotOut(IInventoryLot record)
        {
            throw new NotImplementedException();
        }
    }
}
