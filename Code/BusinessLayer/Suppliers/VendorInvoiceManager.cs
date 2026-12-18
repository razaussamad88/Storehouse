using Common;
using DataLayer;
using DataLayer.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class VendorInvoiceManager : BusinessManager<VendorInvoice>, IBusinessManager
    {
        public void UpdateStatus(object keyValue)
        {
            var tmp = JsonConvert.DeserializeObject(keyValue.ToString(), typeof(List<DocumentStatus>));
            List<DocumentStatus> docStatus = tmp as List<DocumentStatus>;
            VendorInvoice rec = null;

            foreach (DocumentStatus doc in docStatus)
            {
                rec = GetRecord(doc.DocID) as VendorInvoice;
                Document.Receive(rec);

                RepositoryManager<VendorInvoice>.SaveRecord(rec, () => { return UpdateParent(rec); });
            }
        }

        private VendorInvoice GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            VendorInvoice parsedObj = JsonConvert.DeserializeObject(formData.ToString(), typeof(VendorInvoice)) as VendorInvoice;
            //Temp.SampleJSON();

            VendorInvoice obj = Helper.SetKeys(parsedObj) as VendorInvoice;
            RecordIdentity(obj);
            RecordIdentity(obj.VendorInvoiceDetail);

            if (doAutoProceessed)
            {
                Document.Receive(obj);
            }
            else
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Saved;
            }

            return obj;
        }

        public void PersistRecord(object formData, bool doAutoProceessed = false)
        {
            VendorInvoice record = GetConcereteRecord(formData, doAutoProceessed);

            if (record.PK_VendorInvoiceID == 0)
            {
                if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
                    RepositoryManager<VendorInvoice>.InsertTables(record, () => { return UpdateParent(record, true); });
                else
                    RepositoryManager<VendorInvoice>.InsertTables(record, () => { return UpdateParent(record); });
            }
            else
            {
                SupplierRepository.UpdateTables(record, true, () => { return UpdateParent(record); });
            }
        }

        private string UpdateParent(VendorInvoice record, bool inProcess = false)
        {
            string relVal = String.Empty;

            relVal = String.Format("Update VendorOrder Set EnmDocStatus={0}, InProcess={1} Where PK_VendorOrderID={2}",
                        (int)Enumerations.EDocumentStatus.Completed, inProcess ? 1 : 0, record.FK_VendorOrderID
                        );

            return relVal;
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null)
            {
                page = new RecordPage() { PageIndex = -1 };
            }

            VendorInvoice vo = RepositoryManager<VendorInvoice>.GetRecord(recordKey);
            vo.vwVendorInvoiceDetail = SupplierRepository.GetVIDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);
            vo.MarkHiddenField();

            return vo;
        }

        public object GetVORecord(int recordKey, RecordPage page)
        {
            VendorOrder vo = RepositoryManager<VendorOrder>.GetRecord(recordKey);
            vo.vwVendorOrderDetail = SupplierRepository.GetVODetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            return vo;
        }

        public void ListRecords(RecordPage page)
        {
            page.Records = SupplierRepository.GetVIRecord(-1, page.PageIndex, out page.TotalRecord);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            return RepositoryManager<VendorInvoice>.GetSearchRecords(rec);
        }
    }
}