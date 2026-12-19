using Common;
using DataLayer;
using DataLayer.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class AccountPayableManager : BusinessManager<AccountPayable>, IBusinessManager
    {
        public void ListRecords(RecordPage page)
        {
            //page.Records = SupplierRepository.GetGRPSRecord(-1, page.PageIndex, out page.TotalRecord);
            page.Records = RepositoryManager<AccountPayable>.GetPageRecords(-1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            AccountPayable rec = Helper.GetEntity<AccountPayable>(record);

            return RepositoryManager<AccountPayable>.GetSearchRecords(rec);
        }
    }
}