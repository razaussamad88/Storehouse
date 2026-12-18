using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Mvc;

namespace BusinessLayer.Suppliers
{
    public class VendorInvoiceManager : BusinessManager<VendorInvoice>, IBusinessManager
    {
        public void ProcessDocument(object formData)
        {
            PersistRecord(GetConcereteRecord(formData));
        }

        public void SaveRecord(object formData, bool isJSON)
        {
            if (isJSON)
            {
                PersistRecord(GetConcereteRecord(formData, false));
            }
        }

        public void UpdateStatus(object keyValue)
        {
            var tmp = Newtonsoft.Json.JsonConvert.DeserializeObject(keyValue.ToString(), typeof(List<DocumentStatus>));
            List<DocumentStatus> docStatus = tmp as List<DocumentStatus>;
            VendorInvoice rec = null;

            foreach (DocumentStatus doc in docStatus)
            {
                rec = GetRecord(doc.DocID) as VendorInvoice;
                rec.EnmDocStatus = doc.EnmDocStatus;
                rec.ReceivedDate = DateTime.Now;

                DataLayer.RepositoryManager<VendorInvoice>.SaveRecord(rec, true);
            }
        }

        private VendorInvoice GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            var derObj123 = Newtonsoft.Json.JsonConvert.DeserializeObject(formData.ToString(), typeof(VendorInvoice));
            //Temp.SampleJSON();

            VendorInvoice obj = Create(derObj123);
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(obj);

            if (doAutoProceessed)
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Received;
                obj.ReceivedDate = DateTime.Now;
            }
            else
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Saved;
            }

            return obj;
        }

        private void PersistRecord(VendorInvoice record)
        {
            if (record.PK_VendorInvoiceID == 0)
                RepositoryManager<VendorInvoice>.InsertTables(record);
            else
                DataLayer.Repository.SupplierRepository.UpdateTables(record);
        }

        public object GetRecord(string recordKeyJson)
        {
            VendorInvoice record = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorInvoice>(recordKeyJson);

            return RepositoryManager<VendorInvoice>.GetRecord(record.PK_VendorInvoiceID);
        }

        public object GetRecord(int recordKey)
        {
            VendorInvoice vo = RepositoryManager<VendorInvoice>.GetRecord(recordKey);
            vo.vwVendorInvoiceDetail = DataLayer.Repository.SupplierRepository.GetVIDRecord(recordKey);

            return vo;
        }

        public object GetVORecord(int recordKey)
        {
            VendorOrder vo = RepositoryManager<VendorOrder>.GetRecord(recordKey);
            vo.vwVendorOrderDetail = DataLayer.Repository.SupplierRepository.GetVODRecord(recordKey);

            return vo;
        }

        public IEnumerable<object> ListRecords()
        {
            return DataLayer.Repository.SupplierRepository.GetVIRecord(-1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            return RepositoryManager<VendorInvoice>.GetSearchRecords(rec);
        }

        protected override VendorInvoice Create(object obj)
        {
            return Helper.SetKeys(obj as VendorInvoice) as VendorInvoice;
        }
    }
}