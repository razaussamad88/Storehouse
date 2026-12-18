using Common;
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
        protected const int PAGE_SIZE = Global.DEFAULT_PAGE_SIZE;
        protected static object locker = new object();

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
                        /*
						var nextValue = new ObjectParameter("rNextVal", typeof(int));
                        var result = dbContext.usp_GET_NextSequence(CounterName, nextValue);

                        if (Convert.ToInt32(result) == 0)
                            throw new Exception("SP usp_GET_NextSequence, parameters not found in  Meta Counter");

                        return (int)nextValue.Value;
						*/

                        var result = dbContext.usp_GET_NextSequence(CounterName).FirstOrDefault();
                        return result.HasValue ? Convert.ToInt32(result.Value) : 0;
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

        public static IEnumerable<T> GetRecordList(params object[] keys)
        {
            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var tmp = dbContext.Set<T>().Find(keys);

                    //IEnumerable<T> x = tmp;

                    return null;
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

        public static IEnumerable<T> GetPageRecords(uint pageSize = PAGE_SIZE, uint startingPageIndex = 1)
        {
            IEnumerable<T> list = null;
            int recordCount = (int)(startingPageIndex * pageSize);

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    if (recordCount > 0)
                        //list = dbContext.Set<T>().AsNoTracking().Take((int)pageSize).Skip(recordCount).ToList();
                        list = dbContext.Set<T>().AsNoTracking().OrderBy(x => 1).Take((int)pageSize).Skip(recordCount).ToList();
                    else
                        //list = dbContext.Set<T>().AsNoTracking().Distinct().Take(PAGE_SIZE).ToList();
                        list = dbContext.Set<T>().AsNoTracking().Distinct().OrderBy(x => 1).Take(PAGE_SIZE).ToList();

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

        public static IEnumerable<T> GetSearchRecords(T record)
        {
            throw new NotImplementedException();

            // Create a custom WHERE clause, and call that from out of "GetSearchRecords()".

            //using (SystemContext dbContext = new SystemContext)
            //{
            //    //dbContext.Set<Supplier>().Where<Supplier>()
            //}
        }

        /// <summary>
        /// For insertion PrimaryKey is always 0 [isUpdate is false]
        /// </summary>
        /// <param name="record"></param>
        /// <param name="isUpdate"></param>
        /// <returns></returns>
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

        public static bool InsertTables(T record, bool isUpdate = false)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        EFTrick(dbContext);

                        dbContext.Set<T>().Add(record);

                        lock (locker)
                        {
                            recordCount = dbContext.SaveChanges();
                            dbContextTransaction.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        throw ex;
                    }
                    finally
                    {
                        dbContext.Configuration.AutoDetectChangesEnabled = true;
                        dbContext.Dispose();
                    }
                }

                dbContext.Dispose();

                return recordCount > -1;
            }
        }

        /* NOTES: -----------
        When using Entity Framework 6, 
        developers are able to call AddRange and RemoveRange directly on a DbSet, 
        instead of iterating on a collection and calling Add once per instance. 
        The advantage of using the range methods is that the cost of DetectChanges 
        is only paid once for the entire set of entities as opposed to once per each added entity.

        --
        one should avoid having a context instance throughout the life of the application, 
        as well as contexts per thread and static contexts.

        --
        NorthwindEntities dataContext = new NorthwindEntities();
                List lstCus = dataContext.tblCustomers.Take(pageSize)
                .Skip(startingPageIndex * pageSize)
                .ToList();
        */
    }
}