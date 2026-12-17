using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public abstract class RepositoryManager
    {
        private static object locker = new object();

        protected static void EFTrick(SystemContext dbContext)
        {
            dbContext.Configuration.AutoDetectChangesEnabled = false;
            dbContext.Configuration.LazyLoadingEnabled = false;
            dbContext.Configuration.ProxyCreationEnabled = false;
        }

        public static int GetCounter(string CounterName)
        {
            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    lock (locker)
                    {
                        //x = dbContext.usp_GET_NextSequence(CounterName, x);

                        var nextValue = new ObjectParameter("rNextVal", typeof(int));
                        var result = dbContext.usp_GET_NextSequence(CounterName, nextValue);

                        return (int)nextValue.Value;
                    }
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
    }



    public abstract class RepositoryManager<T> : RepositoryManager
        where T : class
    {
        #region Members 
        private static object locker = new object();
        #endregion

        #region Properties
        #endregion

        #region Methods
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

        public static IEnumerable<T> GetPageRecords()
        {
            return GetPageRecords(-1, 0);
        }

        public static IEnumerable<T> GetPageRecords(int pageSize = 10, int startingPageIndex = 1)
        {
            IEnumerable<T> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    if (pageSize * startingPageIndex <= 0)
                        list = dbContext.Set<T>().AsNoTracking().Distinct().ToList();
                    else
                        list = dbContext.Set<T>().AsNoTracking().Take(pageSize).Skip(startingPageIndex * pageSize).ToList();

                    return list;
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

        public static bool SaveRecord(T record, bool isUpdate = false)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    dbContext.Entry(record).State = isUpdate ? EntityState.Modified : EntityState.Added;

                    lock (locker)
                    {
                        recordCount = dbContext.SaveChanges();
                    }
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
        }

        public static bool SaveRecords(IEnumerable<T> records, bool isUpdate = false)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    dbContext.Set<T>().AddRange(records);
                    dbContext.Entry(records).State = isUpdate ? EntityState.Modified : EntityState.Added;

                    lock (locker)
                    {
                        recordCount = dbContext.SaveChanges();
                    }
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
        }
        #endregion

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
}