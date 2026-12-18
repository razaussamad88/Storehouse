using DataLayer;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class VendorOrderManager : BusinessManager, IBusinessManager
    {
        public bool SaveRecord(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            // for insert PrimaryKey is always 0
            return RepositoryManager<VendorOrder>.SaveRecord(rec, rec.PK_VendorOrderID != 0);
        }

        public bool EditRecord(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            return RepositoryManager<VendorOrder>.SaveRecord(rec, rec.PK_VendorOrderID != 0);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<VendorOrder>.GetPageRecords(PAGE_SIZE, 1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            return RepositoryManager<VendorOrder>.GetSearchRecords(rec);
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