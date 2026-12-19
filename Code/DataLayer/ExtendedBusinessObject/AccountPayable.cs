using System;

namespace DataLayer
{
    public partial class AccountPayable : IAccountLedger
    {
        public decimal LedgerAmount { get; set; }
    }
}
