using DataLayer;
using BusinessLayer;
using Common;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BusinessLayer.HousekeepingManager
{
    public class ProductManager : BusinessManager<Product>, IBusinessManager
    {
        public void SaveRecord(FormCollection formData)
        {
            Product obj = Create(formData);
            Product rec = Helper.GetEntity<Product>(obj);

            RepositoryManager<Product>.SaveRecord(rec, rec.PK_ProductID != 0);
        }

        public object GetRecord(string recordKeyJson)
        {
            Product record = Newtonsoft.Json.JsonConvert.DeserializeObject<Product>(recordKeyJson);

            return RepositoryManager<Product>.GetRecord(record.PK_ProductID);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<Product>.GetPageRecords(PAGE_SIZE, 0);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            Product rec = Helper.GetEntity<Product>(record);

            return RepositoryManager<Product>.GetSearchRecords(rec);
        }

        public bool IssueDocument(object record)
        {
            throw new NotImplementedException();
        }

        public bool SubmitDocument(object record)
        {
            throw new NotImplementedException();
        }

        protected override Product Create(object form)
        {
            Product obj = new Product();
            FormCollection formData = form as FormCollection;
            SetKeys(obj, formData);

            obj.Name = formData["Name"];

            decimal tmp = Convert.ToDecimal(formData["CashSellMargin"]);
            obj.CashSellMargin = tmp > 0 ? tmp : 5;

            tmp = Convert.ToDecimal(formData["CreditSellMargin"]);
            obj.CreditSellMargin = tmp > 0 ? tmp : 5;

            obj.IsActive = formData["IsActive"] == null ? false : true;

            return obj;
        }

        private static void SetKeys(Product obj, FormCollection formData)
        {
            if (formData["PK_ProductID"] == null || String.IsNullOrEmpty(formData["PK_ProductID"]) || formData["PK_ProductID"] == "0")
            {
                obj.Code = CodeGenerator.GetCode(ECodeType.Product);
            }
            else
            {
                obj.PK_ProductID = Convert.ToInt32(formData["PK_ProductID"]);
                obj.Code = formData["Code"];
            }
        }

        public void SaveRecord(object jsonFormData)
        {
            throw new NotImplementedException();
        }
    }
}