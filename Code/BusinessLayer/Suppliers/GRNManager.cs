using BusinessLayer.Suppliers.Handler;
using Common;
using DataLayer;
using DataLayer.Repository;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class GRNManager : BusinessManager<GoodsReceiptNote>, IBusinessManager
    {
        private static PayablesHandler APHandler = AccountHandler.CreateHandler<PayablesHandler>();
        //private static ReceivablesHandler ARHandler = AccountHandler.CreateHandler<ReceivablesHandler>();
        private static BuyingLotHandler GRNHandler = AccountHandler.CreateHandler<BuyingLotHandler>();

        public void UpdateStatus(object keyValue)
        {
            List<DocumentStatus> docStatus = GetEntity<List<DocumentStatus>>(keyValue);
            GoodsReceiptNote record = null;

            foreach (DocumentStatus doc in docStatus)
            {
                record = GetRecord(doc.DocID) as GoodsReceiptNote;
                Document.Issue(record);
                RecordIdentity(record);

                //RepositoryManager<GoodsReceiptNote>.SaveRecord(record, UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID));
                ProcessRequest(record);
            }
        }

        public void PersistRecord(object formData, bool doAutoProceessed = false)
        {
            GoodsReceiptNote record = GetConcereteRecord(formData, doAutoProceessed);

            if (record.PK_GoodsReceiptNoteID == 0)
            {
                if (record.EnmDocStatus == (int)EDocumentStatus.Saved)
                    RepositoryManager<GoodsReceiptNote>.InsertTables(record, UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID, true));
                else
                    RepositoryManager<GoodsReceiptNote>.InsertTables(record, UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID));
            }
            else
            {
                if (record.EnmDocStatus == (int)EDocumentStatus.Saved)
                    SupplierRepository.UpdateTables(record, true, UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID, true));
                else
                {
                    //SupplierRepository.UpdateTables(record, true, UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID));
                    //APHandler.Credit(record);
                    //GRNHandler.LotIn(record);
                    ProcessRequest(record, true);
                }
            }
        }

        private void ProcessRequest(GoodsReceiptNote record, bool viaConcereteRecord = false)
        {
            string qryParentStatus = UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID);

            if (viaConcereteRecord)
                SupplierRepository.UpdateTables(record, true, qryParentStatus);
            else
                RepositoryManager<GoodsReceiptNote>.SaveRecord(record, qryParentStatus);

            APHandler.Credit(record);
            GRNHandler.LotIn(record);
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null) { page = new RecordPage(); }

            GoodsReceiptNote obj = (recordKey > 0) ? RepositoryManager<GoodsReceiptNote>.GetRecord(recordKey) : new GoodsReceiptNote();
            obj.vwGoodsReceiptNoteDetail = SupplierRepository.GetGRNDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
        }

        public object GetVIRecord(int recordKey, RecordPage page)
        {
            VendorInvoice obj = (recordKey > 0) ? RepositoryManager<VendorInvoice>.GetRecord(recordKey) : new VendorInvoice();
            obj.vwVendorInvoiceDetail = SupplierRepository.GetVIDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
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
            GoodsReceiptNote parsedObj = GetEntity(formData);
            GoodsReceiptNote obj = Helper.SetKeys(parsedObj) as GoodsReceiptNote;
            RecordIdentity(obj);
            RecordIdentity(obj.GoodsReceiptNoteDetail);

            if (doAutoProceessed)
            {
                Document.Issue(obj);
            }
            else
            {
                obj.EnmDocStatus = (int)EDocumentStatus.Saved;
            }

            return obj;
        }
    }
}