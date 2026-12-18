using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BusinessLayer.Suppliers
{
    public class VendorOrderManager : BusinessManager<VendorOrder>, IBusinessManager
    {
        public void SaveRecord(FormCollection formData)
        {
            VendorOrder obj = Create(formData);
            VendorOrder rec = Helper.GetEntity<VendorOrder>(obj);

            RepositoryManager<VendorOrder>.SaveRecord(rec, rec.PK_VendorOrderID != 0);
        }

        public void SaveRecord(object jsonFormData)
        {
            var derObj123 = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonFormData.ToString(), typeof(VendorOrder));
            //Temp.SampleJSON();

            VendorOrder obj = Create(derObj123);
            VendorOrder rec = Helper.GetEntity<VendorOrder>(obj);

            if (rec.PK_VendorOrderID == 0)
                RepositoryManager<VendorOrder>.InsertTables(rec, rec.PK_VendorOrderID != 0);
            else
                DataLayer.Repository.SupplierRepository.UpdateTables(rec, rec.PK_VendorOrderID != 0);
        }

        public object GetRecord(string recordKeyJson)
        {
            VendorOrder record = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorOrder>(recordKeyJson);

            return RepositoryManager<VendorOrder>.GetRecord(record.PK_VendorOrderID);
        }

        public object GetRecord(int recordKey)
        {
            VendorOrder vo = RepositoryManager<VendorOrder>.GetRecord(recordKey);
            vo.vwVendorOrderDetail = DataLayer.Repository.SupplierRepository.GetRecord(recordKey);

            return vo;
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<VendorOrder>.GetPageRecords(PAGE_SIZE, 0);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorOrder rec = Helper.GetEntity<VendorOrder>(record);

            return RepositoryManager<VendorOrder>.GetSearchRecords(rec);
        }

        public bool IssueDocument(object record)
        {
            throw new NotImplementedException();
        }

        public bool SubmitDocument(object record)
        {
            throw new NotImplementedException();
        }

        /*
        protected override VendorOrder Create(object form)
        {
            VendorOrder obj = new VendorOrder();
            FormCollection formData = form as FormCollection;
            SetKeys(obj, formData);

            //obj.Name = formData["Name"];
            //obj.CashSellMargin = Convert.ToDecimal(formData["CashSellMargin"]);
            //obj.CreditSellMargin = Convert.ToDecimal(formData["CreditSellMargin"]);
            //obj.IsActive = formData["IsActive"] == null ? false : true;

            return obj;
        }
        */

        protected override VendorOrder Create(object obj)
        {
            VendorOrder newObj = obj as VendorOrder;

            SetKeys(newObj);

            return newObj;
        }

        private static void SetKeys(VendorOrder obj)
        {
            if (obj.PK_VendorOrderID == 0)
            {
                obj.Code = CodeGenerator.GetCode(ECodeType.VendorOrder);
            }
        }

        private static void SetKeys(VendorOrder obj, FormCollection formData)
        {
            if (formData["PK_VendorOrderID"] == null || String.IsNullOrEmpty(formData["PK_VendorOrderID"]) || formData["PK_VendorOrderID"] == "0")
            {
                obj.Code = CodeGenerator.GetCode(ECodeType.VendorOrder);
            }
            else
            {
                obj.PK_VendorOrderID = Convert.ToInt32(formData["PK_VendorOrderID"]);
                obj.Code = formData["Code"];
            }
        }
    }
}