using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BusinessLayer.Suppliers
{
    public class VendorOrderManager : BusinessManager<VendorOrder>, IBusinessManager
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
            VendorOrder rec = null;

            foreach (DocumentStatus doc in docStatus)
            {
                rec = GetRecord(doc.DocID) as VendorOrder;
                rec.EnmDocStatus = doc.EnmDocStatus;
                rec.IssueDate = DateTime.Now;

                DataLayer.RepositoryManager<VendorOrder>.SaveRecord(rec, true);
            }
        }

        private VendorOrder GetConcereteRecord(object formData, bool doAutoProceessed = true)
        {
            var derObj123 = Newtonsoft.Json.JsonConvert.DeserializeObject(formData.ToString(), typeof(VendorOrder));
            //Temp.SampleJSON();

            VendorOrder obj = Create(derObj123);
            VendorOrder rec = Helper.GetEntity<VendorOrder>(obj);

            if (doAutoProceessed)
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Issued;
                obj.IssueDate = DateTime.Now;
            }
            else
            {
                obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Saved;
            }

            return obj;
        }

        private void PersistRecord(VendorOrder record)
        {
            if (record.PK_VendorOrderID == 0)
                RepositoryManager<VendorOrder>.InsertTables(record);
            else
                DataLayer.Repository.SupplierRepository.UpdateTables(record);
        }

        public object GetRecord(string recordKeyJson)
        {
            VendorOrder record = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorOrder>(recordKeyJson);

            return RepositoryManager<VendorOrder>.GetRecord(record.PK_VendorOrderID);
        }

        public object GetRecord(int recordKey)
        {
            VendorOrder vo = RepositoryManager<VendorOrder>.GetRecord(recordKey);
            vo.vwVendorOrderDetail = DataLayer.Repository.SupplierRepository.GetVODRecord(recordKey);

            return vo;
        }

        public IEnumerable<object> ListRecords()
        {
            return DataLayer.Repository.SupplierRepository.GetVORecord(-1);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            return RepositoryManager<VendorOrder>.GetSearchRecords(rec);
        }

        protected override VendorOrder Create(object obj)
        {
            //VendorOrder newObj = obj as VendorOrder;

            //SetKeys(newObj);

            //return newObj;

            return Helper.SetKeys(obj as VendorOrder) as VendorOrder;
        }
    }
}