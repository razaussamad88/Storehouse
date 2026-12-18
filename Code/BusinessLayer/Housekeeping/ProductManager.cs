using BusinessLayer;
using DataLayer;
using System;
using System.Collections.Generic;

namespace BusinessLayer.HousekeepingManager
{
    public class ProductManager : BusinessManager, IBusinessManager
    {
        public bool SaveRecord(object record)
        {
            Product rec = Helper.GetEntity<Product>(record);

            // for insert PrimaryKey is always 0
            return RepositoryManager<Product>.SaveRecord(rec, rec.PK_ProductID != 0);
        }

        public bool EditRecord(object record)
        {
            Product rec = Helper.GetEntity<Product>(record);

            return RepositoryManager<Product>.SaveRecord(rec, rec.PK_ProductID != 0);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<Product>.GetPageRecords(PAGE_SIZE, 1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            Product rec = Helper.GetEntity<Product>(record);

            return RepositoryManager<Product>.GetSearchRecords(rec);
        }

        public bool IssueDocument(object record)
        {
            throw new NotImplementedException();
        }

        public bool SubmitDocument(object record)
        {
            throw new NotImplementedException();
        }
    }
}
