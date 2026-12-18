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
            var tmp = JsonConvert.DeserializeObject(keyValue.ToString(), typeof(List<DocumentStatus>));
            List<DocumentStatus> docStatus = tmp as List<DocumentStatus>;
            VendorOrder rec = null;

            foreach (DocumentStatus doc in docStatus)
            {
                rec = GetRecord(doc.DocID) as VendorOrder;
                Document.Issue(rec);

                RepositoryManager<VendorOrder>.SaveRecord(rec, true);
            }
        }

        private VendorOrder GetConcereteRecord(object formData, bool doAutoProceessed)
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

            if (record.PK_VendorOrderID == 0)
                RepositoryManager<VendorOrder>.InsertTables(record);
            else
                SupplierRepository.UpdateTables(record);
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null)
            {
                page = new RecordPage() { PageIndex = -1 };
            }

            VendorOrder vo = RepositoryManager<VendorOrder>.GetRecord(recordKey);
            vo.vwVendorOrderDetail = SupplierRepository.GetVODetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            return vo;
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