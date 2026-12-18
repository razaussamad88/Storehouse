using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BusinessLayer.Suppliers
{
    public class VendorInvoiceManager : BusinessManager<VendorInvoice>, IBusinessManager
    {
        public void SaveRecord(FormCollection formData)
        {
            VendorInvoice obj = Create(formData);
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(obj);

            RepositoryManager<VendorInvoice>.SaveRecord(rec, rec.PK_VendorInvoiceID != 0);
        }

        public object GetRecord(string recordKeyJson)
        {
            VendorInvoice record = Newtonsoft.Json.JsonConvert.DeserializeObject<VendorInvoice>(recordKeyJson);

            return RepositoryManager<VendorInvoice>.GetRecord(record.PK_VendorInvoiceID);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<VendorInvoice>.GetPageRecords(PAGE_SIZE, 0);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            VendorInvoice rec = Helper.GetEntity<VendorInvoice>(record);

            return RepositoryManager<VendorInvoice>.GetSearchRecords(rec);
        }

        public bool IssueDocument(object record)
        {
            throw new NotImplementedException();
        }

        public bool SubmitDocument(object record)
        {
            throw new NotImplementedException();
        }

        protected override VendorInvoice Create(object form)
        {
            VendorInvoice obj = new VendorInvoice();
            FormCollection formData = form as FormCollection;
            SetKeys(obj, formData);

            //obj.Name = formData["Name"];
            //obj.CashSellMargin = Convert.ToDecimal(formData["CashSellMargin"]);
            //obj.CreditSellMargin = Convert.ToDecimal(formData["CreditSellMargin"]);
            //obj.IsActive = formData["IsActive"] == null ? false : true;

            return obj;
        }

        private static void SetKeys(VendorInvoice obj, FormCollection formData)
        {
            if (formData["PK_VendorInvoiceID"] == null || String.IsNullOrEmpty(formData["PK_VendorInvoiceID"]) || formData["PK_VendorInvoiceID"] == "0")
            {
                obj.Code = CodeGenerator.GetCode(ECodeType.VendorInvoice);
            }
            else
            {
                obj.PK_VendorInvoiceID = Convert.ToInt32(formData["PK_VendorInvoiceID"]);
                obj.Code = formData["Code"];
            }
        }

        public void SaveRecord(object jsonFormData)
        {
            throw new NotImplementedException();
        }
    }
}