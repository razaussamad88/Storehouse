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
            List<DocumentStatus> docStatus = GetEntity<List<DocumentStatus>>(keyValue);
            VendorInvoice record = null;

            foreach (DocumentStatus doc in docStatus)
            {
                record = GetRecord(doc.DocID) as VendorInvoice;
                Document.Receive(record);
                RecordIdentity(record);

                RepositoryManager<VendorInvoice>.SaveRecord(record, () => { return UpdateParentStatus<VendorOrder>(record.FK_VendorOrderID); });
            }
        }

        private VendorInvoice GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            VendorInvoice parsedObj = GetEntity(formData);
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
                    RepositoryManager<VendorInvoice>.InsertTables(record, () => { return UpdateParentStatus<VendorOrder>(record.FK_VendorOrderID, true); });
                else
                    RepositoryManager<VendorInvoice>.InsertTables(record, () => { return UpdateParentStatus<VendorOrder>(record.FK_VendorOrderID); });
            }
            else
            {
                if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
                    SupplierRepository.UpdateTables(record, true, () => { return UpdateParentStatus<VendorOrder>(record.FK_VendorOrderID, true); });
                else
                    SupplierRepository.UpdateTables(record, true, () => { return UpdateParentStatus<VendorOrder>(record.FK_VendorOrderID); });
            }
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null) { page = new RecordPage(); }

            VendorInvoice obj = (recordKey > 0) ? RepositoryManager<VendorInvoice>.GetRecord(recordKey) : new VendorInvoice();
            obj.vwVendorInvoiceDetail = SupplierRepository.GetVIDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
        }

        public object GetVORecord(int recordKey, RecordPage page)
        {
            VendorOrder obj = (recordKey > 0) ? RepositoryManager<VendorOrder>.GetRecord(recordKey) : new VendorOrder();
            obj.vwVendorOrderDetail = SupplierRepository.GetVODetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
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