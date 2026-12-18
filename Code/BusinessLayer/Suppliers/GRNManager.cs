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
			List<DocumentStatus> docStatus = GetEntity<List<DocumentStatus>>(keyValue);
			GoodsReceiptNote record = null;

			foreach (DocumentStatus doc in docStatus)
			{
				record = GetRecord(doc.DocID) as GoodsReceiptNote;
				Document.Issue(record);
				RecordIdentity(record);

				RepositoryManager<GoodsReceiptNote>.SaveRecord(record, () => { return UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID ?? 0); });
			}
		}

		public void PersistRecord(object formData, bool doAutoProceessed = false)
		{
			GoodsReceiptNote record = GetConcereteRecord(formData, doAutoProceessed);

			if (record.PK_GoodsReceiptNoteID == 0)
			{
				if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
					RepositoryManager<GoodsReceiptNote>.InsertTables(record, () => { return UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID ?? 0, true); });
				else
					RepositoryManager<GoodsReceiptNote>.InsertTables(record, () => { return UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID ?? 0); });
			}
			else
			{
				if (record.EnmDocStatus == (int)Enumerations.EDocumentStatus.Saved)
					SupplierRepository.UpdateTables(record, true, () => { return UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID ?? 0, true); });
				else
					SupplierRepository.UpdateTables(record, true, () => { return UpdateParentStatus<VendorInvoice>(record.FK_VendorInvoiceID ?? 0); });
			}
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
				obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Saved;
			}

			return obj;
		}
	}
}