using Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer
{
    public abstract class BusinessManager<T>
    {
        private static DocumentManager _mDocumentManager;
        private static object locker = new object();
        protected const int PAGE_SIZE = Global.DEFAULT_PAGE_SIZE;

        protected DocumentManager Document
        {
            get
            {
                lock (locker)
                {
                    if (_mDocumentManager == null)
                        _mDocumentManager = new DocumentManager();
                }

                return _mDocumentManager;
            }
        }

        public BusinessManager()
        { }

        protected static dynamic RecordIdentity<TEntity>(TEntity record)
        {
            dynamic rec = record;

            // is List
            if (!record.GetType().IsGenericType)
            {
                rec.CreatedOn = DateTime.Now;
                rec.UpdatedOn = DateTime.Now;
                rec.CreatedBy = 1;
                rec.UpdatedBy = 1;
            }
            else
            {
                foreach (dynamic r in rec)
                {
                    r.CreatedOn = DateTime.Now;
                    r.UpdatedOn = DateTime.Now;
                    r.CreatedBy = 1;
                    r.UpdatedBy = 1;
                }
            }

            return rec;
        }

        protected T GetEntity(object jsonObject)
        {
            return JsonConvert.DeserializeObject<T>(jsonObject.ToString());
        }

        protected TEntity GetEntity<TEntity>(object jsonObject)
        {
            return JsonConvert.DeserializeObject<TEntity>(jsonObject.ToString());
        }
    }
}