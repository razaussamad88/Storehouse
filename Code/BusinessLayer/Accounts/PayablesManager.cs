using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BusinessLayer.Suppliers
{
    public interface IDemoData
    {
        //IQueryable<Footballer> GetFootballers();
        IQueryable<object> GetData();
    }

    public class PayablesManager : BusinessManager<AccountPayable>, IBusinessManager
    {
        public IEnumerable<object> GetData2(int? page, bool ajaxCall)
        {
            int psize = ajaxCall ? 13 : -1;

            //IEnumerable<object> x = RepositoryManager<AccountPayable>.GetPageRecords(page.Value - 1, psize).AsQueryable();

            //return x;


            return RepositoryManager<AccountPayable>.GetPageRecords(page.Value - 1, psize, p => p.TransactionDate).AsQueryable();
        }

        public IOrderedQueryable<object> GetOrderedData(int? page, bool ajaxCall)
        {
            int psize = ajaxCall ? 12 : -1;

            return RepositoryManager<AccountPayable>
                .GetPageRecords(page.Value - 1, psize, p => p.TransactionDate)
                .AsQueryable()
                .OrderByDescending(p => p.TransactionDate);
        }
    }
}