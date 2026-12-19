using DataLayer;

namespace BusinessLayer.Suppliers.Handler
{
    public interface IAccountHandler<T>
    {
        bool Credit(T record);
        bool Debit(T record);
    }

    public abstract partial class AccountHandler
    {
        public static THandler CreateHandler<THandler>()
            where THandler : new()
        {
            return new THandler();
        }
    }

    public class PayablesHandler : BusinessManager, IAccountHandler<IAccountLedger>
    {
        public bool Credit(IAccountLedger record)
        {
            AccountPayable rec = new AccountPayable();
            rec.Credit = record.LedgerAmount;
            rec.Description = string.Empty;
            RecordIdentity(rec);

            rec.TransactionDate = rec.CreatedOn;

            return RepositoryManager<AccountPayable>.SaveRecord(rec);
        }

        public bool Debit(IAccountLedger record)
        {
            AccountPayable rec = new AccountPayable();
            rec.Debit = record.LedgerAmount;
            rec.Description = string.Empty;
            RecordIdentity(rec);

            rec.TransactionDate = rec.CreatedOn;

            return RepositoryManager<AccountPayable>.SaveRecord(rec);
        }
    }

    public class ReceivablesHandler : BusinessManager, IAccountHandler<IAccountLedger>
    {
        public bool Credit(IAccountLedger record)
        {
            AccountReceivable rec = new AccountReceivable();
            rec.Credit = record.LedgerAmount;
            rec.Description = string.Empty;
            RecordIdentity(rec);

            rec.TransactionDate = rec.CreatedOn;

            return RepositoryManager<AccountReceivable>.SaveRecord(rec);
        }

        public bool Debit(IAccountLedger record)
        {
            AccountReceivable rec = new AccountReceivable();
            rec.Debit = record.LedgerAmount;
            rec.Description = string.Empty;
            RecordIdentity(rec);

            rec.TransactionDate = rec.CreatedOn;

            return RepositoryManager<AccountReceivable>.SaveRecord(rec);
        }
    }
}
