using Common;
using DataLayer;
using DataLayer.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class GRNManager : BusinessManager<GoodsReceiptNote>, IBusinessManager
    {
        public void UpdateStatus(object keyValue)
        {
            var tmp = JsonConvert.DeserializeObject(keyValue.ToString(), typeof(List<DocumentStatus>));
            List<DocumentStatus> docStatus = tmp as List<DocumentStatus>;
            GoodsReceiptNote rec = null;

            foreach (DocumentStatus doc in docStatus)
            {
                rec = GetRecord(doc.DocID) as GoodsReceiptNote;
                Document.Issue(rec);

                RepositoryManager<GoodsReceiptNote>.SaveRecord(rec, () => { return UpdateParent(rec); });
            }
        }

        public void PersistRecord(object formData, bool doAutoProceessed = false)
        {
            GoodsReceiptNote record = GetConcereteRecord(formData, doAutoProceessed);

            if (record.PK_GoodsReceiptNoteID == 0)
            {
                if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
                    RepositoryManager<GoodsReceiptNote>.InsertTables(record, () => { return UpdateParent(record, true); });
                else
                    RepositoryManager<GoodsReceiptNote>.InsertTables(record, () => { return UpdateParent(record); });
            }
            else
                SupplierRepository.UpdateTables(record, true, () => { return UpdateParent(record); });
        }

        private string UpdateParent(GoodsReceiptNote record, bool inProcess = false)
        {
            string relVal = String.Empty;

            relVal = String.Format("Update VendorInvoice Set EnmDocStatus={0}, InProcess={1} Where PK_VendorInvoiceID={2}",
                        (int)Enumerations.EDocumentStatus.Completed, inProcess ? 1 : 0, -1
                        );

            return relVal;
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null)
            {
                page = new RecordPage() { PageIndex = -1 };
            }

            GoodsReceiptNote grn = RepositoryManager<GoodsReceiptNote>.GetRecord(recordKey);
            grn.vwGoodsReceiptNoteDetail = SupplierRepository.GetGRNDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            return grn;
        }

        public object GetVIRecord(int recordKey, RecordPage page)
        {
            VendorInvoice vi = RepositoryManager<VendorInvoice>.GetRecord(recordKey);
            vi.vwVendorInvoiceDetail = SupplierRepository.GetVIDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            return vi;
        }

        public void ListRecords(RecordPage page)
        {
            page.Records = SupplierRepository.GetGRNRecord(-1, page.PageIndex, out page.TotalRecord);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            GoodsReceiptNote rec = Helper.GetEntity<GoodsReceiptNote>(record);

            return RepositoryManager<GoodsReceiptNote>.GetSearchRecords(rec);
        }

        private GoodsReceiptNote GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            GoodsReceiptNote parsedObj = JsonConvert.DeserializeObject(formData.ToString(), typeof(GoodsReceiptNote)) as GoodsReceiptNote;
            //Temp.SampleJSON();

            GoodsReceiptNote obj = Helper.SetKeys(parsedObj) as GoodsReceiptNote;
            RecordIdentity(obj);
            RecordIdentity(obj.GoodsReceiptNoteDetail);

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
    }
}