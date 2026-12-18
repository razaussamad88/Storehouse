using Common;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Mvc;

namespace BusinessLayer.HousekeepingManager
{
    public class SupplierManager : BusinessManager<Supplier>, IBusinessManager
    {
        public void SaveRecord(object formData, bool isJSON)
        {
            if (!isJSON)
            {
                Supplier obj = Create(formData);
            Supplier rec = Helper.GetEntity<Supplier>(obj);

                // for insert PrimaryKey is always 0
                RepositoryManager<Supplier>.SaveRecord(rec, rec.PK_SupplierID != 0);
            }
        }

        public object GetRecord(string recordKeyJson)
        {
            Supplier record = Newtonsoft.Json.JsonConvert.DeserializeObject<Supplier>(recordKeyJson);

            return RepositoryManager<Supplier>.GetRecord(record.PK_SupplierID);
        }

        public IEnumerable<object> ListRecords()
        {
            return RepositoryManager<Supplier>.GetPageRecords(PAGE_SIZE, 0);
        }

        public IEnumerable<object> SearchRecords(object record)
        {
            Supplier rec = Helper.GetEntity<Supplier>(record);

            return RepositoryManager<Supplier>.GetSearchRecords(rec);
        }

        public bool IssueDocument(object record)
        {
            throw new NotImplementedException();
        }

        public bool SubmitDocument(object record)
        {
            throw new NotImplementedException();
        }

        protected override Supplier Create(object form)
        {
            //Supplier obj = new Supplier();
            //FormCollection formData = form as FormCollection;
            //SetKeys(obj, formData);

            NameValueCollection formData = form as NameValueCollection;
            Supplier obj = SetKeys(formData);
            //

            obj.Name = formData["Name"];
            obj.Address = formData["Address"];
            obj.Contact = formData["Contact"];
            obj.Description = formData["Description"];
            obj.Email = formData["Email"];
            obj.Weblink = formData["Weblink"];
            obj.IsActive = formData["IsActive"] == null ? false : true;
            //obj.IsActive = Convert.ToBoolean(formData["IsActive"]);

            return obj;

            // hack for MVC checkbox handling
            //object[] objs = formData["IsActive"].ToString().Split(',');

            //if (objs.Length > 1)
            //{
            //    bool tmp;

            //    // pick first one, because first value is correct
            //    if (Boolean.TryParse(objs[0].ToString(), out tmp))
            //        obj.IsActive = tmp;
            //}
            //else
            //    obj.IsActive = Convert.ToBoolean(formData["IsActive"]);
            // hack for MVC checkbox handling
        }

        private static Supplier SetKeys(NameValueCollection formData)
        {
            Supplier obj = new Supplier();

            if (formData["PK_SupplierID"] == null || String.IsNullOrEmpty(formData["PK_SupplierID"]) || formData["PK_SupplierID"] == "0")
            {
                obj.Code = CodeGenerator.GetCode(ECodeType.Supplier);
            }
            else
            {
                obj.PK_SupplierID = Convert.ToInt32(formData["PK_SupplierID"]);
                obj.Code = formData["Code"];
            }

            return obj;
        }
    }
}