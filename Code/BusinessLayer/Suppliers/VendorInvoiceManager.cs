using DataLayer;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class VendorInvoiceManager : BusinessManager, IBusinessManager
    {
        public bool SaveRecord(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            // for insert PrimaryKey is always 0
            return RepositoryManager<VendorInvoice>.SaveRecord(rec, rec.PK_VendorInvoice != 0);
        }

        public bool EditRecord(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            return RepositoryManager<VendorInvoice>.SaveRecord(rec, rec.PK_VendorInvoice != 0);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<VendorInvoice>.GetPageRecords(PAGE_SIZE, 1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            return RepositoryManager<VendorInvoice>.GetSearchRecords(rec);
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