using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public abstract class RepositoryManager<T>
        where T : class
    {
        #region Members 
        //private static SystemContext _dbContext = null;
        #endregion

        #region Properties
        // This is very bad practice for EF
        //private static SystemContext DbContext
        //{
        //    get
        //    {
        //        if (_dbContext == null)
        //            _dbContext = new SystemContext();

        //        return _dbContext;
        //    }
        //}

        private static SystemContext __mDbContext = null;
        #endregion

        #region Methods
        //public static T GetRecord(params object[] keys)
        //{
        //    try
        //    {
        //        return __mDbContext.Set<T>().Find(keys);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static T GetRecord(params object[] keys)
        {
            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    return dbContext.Set<T>().Find(keys);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    dbContext.Configuration.AutoDetectChangesEnabled = true;
                    dbContext.Dispose();
                }
            }
        }

        //public static IEnumerable<T> GetAllRecords()
        //{
        //    try
        //    {
        //        return __mDbContext.Set<T>().Take(10);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static IEnumerable<T> GetAllRecords(int pageSize = 25, int startingPageIndex = 1)
        {
            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    //dbContext.Products.MergeOption = MergeOption.NoTracking;

                    //var objectContext = ((System.Data.Entity.Infrastructure.IObjectContextAdapter)dbContext).ObjectContext;
                    //ObjectSet<T> set = objectContext.CreateObjectSet<T>();
                    //set.MergeOption = MergeOption.OverwriteChanges;

                    //var temp = dbContext.Set<T>().Take(pageSize).Skip(startingPageIndex * pageSize);
                    //((ObjectQuery)temp).MergeOption = MergeOption.NoTracking;

                    return dbContext.Set<T>().AsNoTracking().Take(pageSize).Skip(startingPageIndex * pageSize).ToList();

                    //return dbContext.Set<T>().Take(pageSize).Skip(startingPageIndex * pageSize).ToList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    dbContext.Configuration.AutoDetectChangesEnabled = true;
                    dbContext.Dispose();
                }
            }
        }

        static object locker = new object();

        public static bool SaveRecord(T record, bool isUpdate = false)
        {
            __mDbContext.Configuration.LazyLoadingEnabled = false;
            __mDbContext.Configuration.ProxyCreationEnabled = false;
            __mDbContext.Configuration.AutoDetectChangesEnabled = false;

            int recordCount = -1;

            try
            {
                if (__mDbContext.Entry(record).State != EntityState.Detached)
                    __mDbContext.Entry(record).Reload();

                __mDbContext.Entry(record).State = isUpdate ? EntityState.Modified : EntityState.Added;

                lock (locker)
                {
                    recordCount = __mDbContext.SaveChanges();
                }
                __mDbContext.Entry(record).Reload();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return (recordCount > 0) ? true : false;
        }

        /*
        public static bool SaveRecord(T record, bool isUpdate = false)
        {
            DbContext.Configuration.LazyLoadingEnabled = false;
            DbContext.Configuration.ProxyCreationEnabled = false;

            int recordCount = -1;

            if (!AttachRecord(record, isUpdate))
            {
                if (isUpdate)
                {
                    DbContext.Set<T>().Add(record);
                    DbContext.Entry(record).State = EntityState.Modified;
                }
                else
                    DbContext.Set<T>().Add(record);
            }

            recordCount = DbContext.SaveChanges();

            return (recordCount > 0) ? true : false;
        }

        private static bool AttachRecord(T record, bool isUpdate = false)
        {
            bool isAttached = true;

            if (DbContext.Entry(record).State == EntityState.Detached)
            {
                DbContext.Set<T>().Attach(record);
                isAttached = false;

                if (isUpdate)
                {
                    DbContext.Entry(record).State = EntityState.Modified;
                }
            }

            return isAttached;
        }
        */

        public static bool SaveBatchRecord(IEnumerable<T> records, bool isUpdate = false)
        {
            throw new Exception("no method implemented");

            int recordCount = -1;

            if (isUpdate)
            {
                __mDbContext.Set<T>().AddRange(records);

                foreach (var rec in records)
                    __mDbContext.Entry<T>(rec).State = EntityState.Modified;
            }
            else
                __mDbContext.Set<T>().AddRange(records);

            recordCount = __mDbContext.SaveChanges();

            return (recordCount > 0) ? true : false;
        }
        #endregion

        public static bool Save(T record, bool isUpdate = false)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    //if (dbContext.Entry(record).State != EntityState.Detached)
                    //    dbContext.Entry(record).Reload();

                    dbContext.Entry(record).State = isUpdate ? EntityState.Modified : EntityState.Added;

                    lock (locker)
                    {
                        recordCount = dbContext.SaveChanges();
                    }

                    //dbContext.Entry(record).Reload();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    dbContext.Configuration.AutoDetectChangesEnabled = true;
                    dbContext.Dispose();
                }

                return recordCount > -1;
            }

            /*
            When using Entity Framework 6, 
            developers are able to call AddRange and RemoveRange directly on a DbSet, 
            instead of iterating on a collection and calling Add once per instance. 
            The advantage of using the range methods is that the cost of DetectChanges 
            is only paid once for the entire set of entities as opposed to once per each added entity.
            */

            /*
            one should avoid having a context instance throughout the life of the application, 
            as well as contexts per thread and static contexts.
            */

            /*
            NorthwindEntities dataContext = new NorthwindEntities();
                    List lstCus = dataContext.tblCustomers.Take(pageSize)
                    .Skip(startingPageIndex * pageSize)
                    .ToList();
            */
        }

        private static void EFTrick(SystemContext dbContext)
        {
            dbContext.Configuration.AutoDetectChangesEnabled = false;
            dbContext.Configuration.LazyLoadingEnabled = false;
            dbContext.Configuration.ProxyCreationEnabled = false;
        }
    }
}
