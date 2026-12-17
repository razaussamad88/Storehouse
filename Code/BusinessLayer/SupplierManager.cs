using DataLayer;
using System;
using System.Collections.Generic;

namespace BusinessLayer
{
    //public class SupplierManager : IBusinessManager<Supplier>
    public class SupplierManager
    {
        private Supplier mSupplier = null;

        public object Create()
        {
            mSupplier = new Supplier();

            return mSupplier;
        }

        public object Create(string Code, string Name, string Address, decimal? Contact,
            string Description, string Email, string Weblink, bool IsActive)
        {
            mSupplier = new Supplier();
            mSupplier.Code = CodeGenerator.GetCode(ECodeType.SUP);
            mSupplier.Name = Name;
            mSupplier.Address = Address;
            mSupplier.Contact = Contact;
            mSupplier.Description = Description;
            mSupplier.Email = Email;
            mSupplier.Weblink = Weblink;
            mSupplier.IsActive = IsActive;

            return mSupplier;
        }

        public object GetRecord(params object[] keys)
        {
            return RepositoryManager<Supplier>.GetRecord(keys);
        }

        public IEnumerable<object> GetPageRecords()
        {
            return RepositoryManager<Supplier>.GetPageRecords();
        }

        public bool SaveRecord(object record)
        {
            if (!(record is Supplier))
                throw new Exception("Supplier type record required in parameter.");

            Supplier rec = record as Supplier;

            // for insert PrimaryKey is always 0
            return RepositoryManager<Supplier>.SaveRecord(rec, rec.PK_SupplierID != 0);
        }
    }
}
