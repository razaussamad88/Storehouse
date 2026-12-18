using Common;
using DataLayer;
using DataLayer.Repository;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class VendorOrderManager : BusinessManager<VendorOrder>, IBusinessManager
    {
        public void UpdateStatus(object keyValue)
        {
            List<DocumentStatus> docStatus = GetEntity<List<DocumentStatus>>(keyValue);
            VendorOrder record = null;

            foreach (DocumentStatus doc in docStatus)
            {
                record = GetRecord(doc.DocID) as VendorOrder;
                Document.Issue(record);
                RecordIdentity(record);

                RepositoryManager<VendorOrder>.SaveRecord(record, true);
            }
        }
        private VendorOrder GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            VendorOrder parsedObj = JsonConvert.DeserializeObject(formData.ToString(), typeof(VendorOrder)) as VendorOrder;
            //Temp.SampleJSON();

            VendorOrder obj = Helper.SetKeys(parsedObj) as VendorOrder;
            RecordIdentity(obj);
            RecordIdentity(obj.VendorOrderDetail);

            if (doAutoProceessed)
            {
                Document.Issue(obj);
            }
            else
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Saved;
            }

            return obj;
        }


        public void PersistRecord(object formData, bool doAutoProceessed = false)
        {
            VendorOrder record = GetConcereteRecord(formData, doAutoProceessed);

            // only self table (VendorOrder), requires to update / insert
            if (record.PK_VendorOrderID == 0)
            {
                RepositoryManager<VendorOrder>.InsertTables(record);
            }
            else
            {
                SupplierRepository.UpdateTables(record, true);
            }
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null) { page = new RecordPage(); }

            VendorOrder obj = (recordKey > 0) ? RepositoryManager<VendorOrder>.GetRecord(recordKey) : new VendorOrder();
            obj.vwVendorOrderDetail = SupplierRepository.GetVODetailRecord(recordKey, page.PageIndex, out page.TotalRecord);
            obj.MarkHiddenField();

            return obj;
        }

        public void ListRecords(RecordPage page)
        {
            page.Records = SupplierRepository.GetVORecord(-1, page.PageIndex, out page.TotalRecord);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            return RepositoryManager<VendorOrder>.GetSearchRecords(rec);
        }
    }
}