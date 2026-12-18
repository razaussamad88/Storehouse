using Common;
using DataLayer;
using DataLayer.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer.Suppliers
{
    public class GRPaymentSlipManager : BusinessManager<GoodsReceivedPaymentSlip>, IBusinessManager
    {
        public void UpdateStatus(object keyValue)
        {
            List<DocumentStatus> docStatus = GetEntity<List<DocumentStatus>>(keyValue);
            GoodsReceivedPaymentSlip record = null;

            foreach (DocumentStatus doc in docStatus)
            {
                record = GetRecord(doc.DocID) as GoodsReceivedPaymentSlip;
                Document.Issue(record);
                RecordIdentity(record);

                RepositoryManager<GoodsReceivedPaymentSlip>.SaveRecord(record, () => { return UpdateParentStatus<GoodsReceiptNote>(record.FK_GoodsReceiptNoteID); });
            }
        }

        public void PersistRecord(object formData, bool doAutoProceessed = false)
        {
            GoodsReceivedPaymentSlip record = GetConcereteRecord(formData, doAutoProceessed);

            if (record.PK_GoodsReceivedPaymentSlipID == 0)
            {
                if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
                    RepositoryManager<GoodsReceivedPaymentSlip>.SaveRecord(record, false, () => { return UpdateParentStatus<GoodsReceiptNote>(record.FK_GoodsReceiptNoteID, true); });
                else
                    RepositoryManager<GoodsReceivedPaymentSlip>.SaveRecord(record, false, () => { return UpdateParentStatus<GoodsReceiptNote>(record.FK_GoodsReceiptNoteID); });
            }
            else
            {
                if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
                    RepositoryManager<GoodsReceivedPaymentSlip>.SaveRecord(record, () => { return UpdateParentStatus<GoodsReceiptNote>(record.FK_GoodsReceiptNoteID, true); });
                else
                    RepositoryManager<GoodsReceivedPaymentSlip>.SaveRecord(record, () => { return UpdateParentStatus<GoodsReceiptNote>(record.FK_GoodsReceiptNoteID); });
            }
        }
		
        private string UpdateParent(GoodsReceivedPaymentSlip record, bool inProcess = false)
        {
            string relVal = String.Empty;

            relVal = String.Format("Update GoodsReceiptNote Set {0} InProcess={1} Where PK_GoodsReceiptNoteID={2}",
                        inProcess ?
                            String.Empty :
                            String.Format("EnmDocStatus={0},", ((int)Enumerations.EDocumentStatus.Completed)),
                        inProcess ? 1 : 0,
                        record.FK_GoodsReceiptNoteID
                        );

            return relVal;
        }

        public object GetRecord(int recordKey, RecordPage page = null)
        {
            if (page == null) { page = new RecordPage(); }

            GoodsReceivedPaymentSlip obj = (recordKey > 0) ? RepositoryManager<GoodsReceivedPaymentSlip>.GetRecord(recordKey) : new GoodsReceivedPaymentSlip();
            obj.vwGoodsReceivedPaymentSlipDetail = SupplierRepository.GetGRPSDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
        }

        public object GetGRNRecord(int recordKey, RecordPage page)
        {
            GoodsReceiptNote obj = (recordKey > 0) ? RepositoryManager<GoodsReceiptNote>.GetRecord(recordKey) : new GoodsReceiptNote();
            obj.vwGoodsReceiptNoteDetail = SupplierRepository.GetGRNDetailRecord(recordKey, page.PageIndex, out page.TotalRecord);

            if (recordKey > 0)
                obj.MarkHiddenField();

            return obj;
        }

        public void ListRecords(RecordPage page)
        {
            page.Records = SupplierRepository.GetGRPSRecord(-1, page.PageIndex, out page.TotalRecord);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            GoodsReceivedPaymentSlip rec = Helper.GetEntity<GoodsReceivedPaymentSlip>(record);

            return RepositoryManager<GoodsReceivedPaymentSlip>.GetSearchRecords(rec);
        }

        private GoodsReceivedPaymentSlip GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            GoodsReceivedPaymentSlip parsedObj = GetEntity(formData);
            GoodsReceivedPaymentSlip obj = Helper.SetKeys(parsedObj) as GoodsReceivedPaymentSlip;
            RecordIdentity(obj);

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