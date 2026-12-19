using Common;
using DataLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BusinessLayer
{
    //public delegate string ChangedStatusEventHandler(Type sender, int parentKey, bool inProcess = false, EDocumentStatus docStatus = EDocumentStatus.Completed);

    public class ChangedStatus
    {
        public int parentKey;
        public Type parentType;
        public bool inProcess = false;
        public EDocumentStatus docStatus = EDocumentStatus.Completed;
    }

    public abstract class BusinessManager
    {
        private static void _RecordIdentity(dynamic record)
        {
            if (Convert.ToDateTime(record.CreatedOn) == DateTime.MinValue)
            {
                record.CreatedOn = DateTime.Now;
                record.CreatedBy = 1;
            }

            record.UpdatedOn = DateTime.Now;
            record.UpdatedBy = 1;
        }

        protected static dynamic RecordIdentity<TEntity>(TEntity record)
        {
            dynamic rec = record;

            // is List
            if (!record.GetType().IsGenericType)
            {
                _RecordIdentity(record);
            }
            else
            {
                foreach (dynamic r in rec)
                {
                    _RecordIdentity(r);
                }
            }

            return rec;
        }
    }

    public abstract class BusinessManager<T> : BusinessManager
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

        protected T GetEntity(object jsonObject)
        {
            return JsonConvert.DeserializeObject<T>(jsonObject.ToString());
        }

        protected TEntity GetEntity<TEntity>(object jsonObject)
        {
            return JsonConvert.DeserializeObject<TEntity>(jsonObject.ToString());
        }

        protected string UpdateParentStatus<TParent>(int parentKey, bool inProcess = false, EDocumentStatus docStatus = EDocumentStatus.Completed)
        {
            string relVal = String.Empty;

            relVal = String.Format("Update {3} Set {0} InProcess={1} Where PK_{3}ID={2}",
                        inProcess ?
                            String.Empty :
                            String.Format("EnmDocStatus={0},", (int)docStatus),
                        inProcess ? 1 : 0,
                        parentKey,
                        typeof(TParent).Name
                        );

            return relVal;
        }

        protected T GetPage
        {
            get
            { return Activator.CreateInstance<T>(); }
        }
    }
}