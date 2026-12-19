using Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class UnitOfWork : IUnitOfWork
    {
        public SystemContext Ctx { get; private set; }

        public DbContextTransaction Txn
        {
            get
            {
                DbContextTransaction tran = Ctx.Database.CurrentTransaction == null ?
                    Ctx.Database.BeginTransaction() : Ctx.Database.CurrentTransaction;

                return tran;
            }
        }

        public static IUnitOfWork Start()
        {
            return new UnitOfWork((new SystemContext()));
        }

        public UnitOfWork(SystemContext context)
        {
            //_tran = context.Database.BeginTransaction();
            context.Database.BeginTransaction();
            Ctx = context;
        }

        public void Commit()
        {
            try
            {
                if (Ctx.Database.CurrentTransaction != null)
                    Ctx.Database.CurrentTransaction.Commit();
            }
            catch (Exception ex)
            {
                Ctx.Database.CurrentTransaction.Rollback();
                throw ex;
            }
            finally
            {
                Ctx.Dispose();
            }
        }
    }

    public interface IUnitOfWork
    {
        SystemContext Ctx { get; }
        DbContextTransaction Txn { get; }
        void Commit();
        //void Rollback();
    }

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
                        var nextValue = new ObjectParameter("rNextVal", typeof(int));
                        var result = dbContext.usp_GET_NextSequence(CounterName, nextValue);

                        if (Convert.ToInt32(result) == 0)
                            throw new Exception("SP usp_GET_NextSequence, parameters not found in  Meta Counter");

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

        public static IEnumerable<ComboItem> GetDataCombo(string objType, EDocumentStatus docStatus = EDocumentStatus.None, object selectedValue = null)
        {
            IEnumerable<ComboItem> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    switch (objType)
                    {
                        case "Supplier":
                            list = selectedValue == null ?
                                        (from x in dbContext.Supplier
                                         where x.IsActive == true
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_SupplierID
                                         }).ToList()
                                         :
                                         (from x in dbContext.Supplier
                                          where x.IsActive == true && x.PK_SupplierID == (int)selectedValue
                                          select new ComboItem
                                          {
                                              Code = x.Code,
                                              Id = x.PK_SupplierID
                                          }).ToList();
                            break;

                        case "GoodsReceiptNote":
                            list = selectedValue == null ?
                                        (from x in dbContext.GoodsReceiptNote
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_GoodsReceiptNoteID
                                         }).ToList()
                                         :
                                        (from x in dbContext.GoodsReceiptNote
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false && x.PK_GoodsReceiptNoteID == (int)selectedValue
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_GoodsReceiptNoteID
                                         }).ToList();
                            break;

                        case "GoodsReceivedPaymentSlip":
                            list = selectedValue == null ?
                                        (from x in dbContext.GoodsReceivedPaymentSlip
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_GoodsReceivedPaymentSlipID
                                         }).ToList()
                                         :
                                        (from x in dbContext.GoodsReceivedPaymentSlip
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false && x.PK_GoodsReceivedPaymentSlipID == (int)selectedValue
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_GoodsReceivedPaymentSlipID
                                         }).ToList();
                            break;

                        case "BuyingLot":
                            list = (from x in dbContext.BuyingLot
                                    select new ComboItem
                                    {
                                        Code = x.LotNumber,
                                        Id = x.PK_BuyingLotID
                                    }).ToList();
                            break;

                        case "MessageTemplate":
                            list = (from x in dbContext.MessageTemplate
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_MessageTemplateID
                                    }).ToList();
                            break;

                        case "PurchaseReturn":
                            list = (from x in dbContext.PurchaseReturn
                                    where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_PurchaseReturnID
                                    }).ToList();
                            break;

                        case "VendorInvoice":
                            list = selectedValue == null ?
                                        (from x in dbContext.VendorInvoice
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_VendorInvoiceID
                                         }).ToList()
                                         :
                                        (from x in dbContext.VendorInvoice
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false && x.PK_VendorInvoiceID == (int)selectedValue
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_VendorInvoiceID
                                         }).ToList();
                            break;

                        case "VendorOrder":
                            list = selectedValue == null ?
                                        (from x in dbContext.VendorOrder
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_VendorOrderID
                                         }).ToList()
                                         :
                                        (from x in dbContext.VendorOrder
                                         where (docStatus == EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                         && x.InProcess == false && x.PK_VendorOrderID == (int)selectedValue
                                         select new ComboItem
                                         {
                                             Code = x.Code,
                                             Id = x.PK_VendorOrderID
                                         }).ToList();
                            break;

                        case "Product":
                            list = (from x in dbContext.Product
                                    where x.IsActive == true
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_ProductID
                                    }).ToList();
                            break;

                        case "SysUser":
                            list = selectedValue == null ?
                                        (from x in dbContext.SysUser
                                         select new ComboItem
                                         {
                                             Code = x.Name,
                                             Id = x.PK_SysUserID
                                         }).ToList()
                                         :
                                         (from x in dbContext.SysUser
                                          where x.PK_SysUserID == (int)selectedValue
                                          select new ComboItem
                                          {
                                              Code = x.Name,
                                              Id = x.PK_SysUserID
                                          }).ToList();
                            break;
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

                return list;
            }
        }

        public static IEnumerable<ComboItem> GetEnumCombo(int enumId)
        {
            IEnumerable<ComboItem> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    list = (from x in dbContext.vwEnumeration
                            where x.PK_EnumerationValueID == enumId
                            select new ComboItem
                            {
                                Id = x.PK_EnumerationValueID,
                                Code = x.Value
                            }).ToList();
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

                return list;
            }
        }
    }

    public abstract class RepositoryManager<T> : RepositoryManager
        where T : class
    {
        #region Methods
        public static T GetRecord(params object[] keys)
        {
            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var list = dbContext.Set<T>().Find(keys);

                    if (list == null)
                        return dbContext.Set<T>().DefaultIfEmpty().FirstOrDefault();
                    else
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

        public static IEnumerable<T> GetPageRecords<TKey>(int pageIndex = 0, int pageSize = -1, Expression<Func<T, TKey>> orderExpr = null)
        {
            IEnumerable<T> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    int curPageSize = (pageSize <= 0) ? Global.DEFAULT_PAGE_SIZE : pageSize;
                    int skipRecord = pageIndex * curPageSize;

                    if (orderExpr != null)
                    {
                        if (pageSize > 0)
                            list =
                                dbContext.Set<T>()
                                .AsNoTracking()
                                .OrderByDescending(orderExpr)
                                .Skip(skipRecord)
                                .Take(curPageSize)
                                .ToList();
                        else
                            list =
                                dbContext.Set<T>()
                                .AsNoTracking()
                                .OrderByDescending(orderExpr)
                                .ToList();
                    }
                    else
                    {
                        list =
                            dbContext.Set<T>()
                            .AsNoTracking()
                            .ToList();
                    }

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

        public static IEnumerable<T> GetPageRecords(int pageIndex = 0, int pageSize = -1)
        {
            IEnumerable<T> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    int curPageSize = (pageSize <= 0) ? Global.DEFAULT_PAGE_SIZE : pageSize;
                    int skipRecord = pageIndex * curPageSize;

                    //if (skipRecord > 0)
                    if (pageSize > 0)
                        list =
                            dbContext.Set<T>()
                            .AsNoTracking()
                            .OrderBy(x => 1)
                            .Skip(skipRecord)
                            .Take(curPageSize)
                            .ToList();
                    else
                        list =
                            dbContext.Set<T>()
                            .AsNoTracking()
                            .OrderBy(x => 1)
                            .ToList();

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

        public static bool SaveRecord(T record)
        {
            return SaveRecord(record, false);
        }

        public static bool SaveRecord(T record, string qParentStatusUpdate = null)
        {
            return SaveRecord(record, true, qParentStatusUpdate);
        }

        public static bool SaveRecord(T record, bool isUpdate = false, string qParentStatusUpdate = null)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        EFTrick(dbContext);
                        dbContext.Entry(record).State = isUpdate ? EntityState.Modified : EntityState.Added;

                        lock (locker)
                        {
                            if (!String.IsNullOrEmpty(qParentStatusUpdate))
                            {
                                dbContext.Database.ExecuteSqlCommand(qParentStatusUpdate);
                            }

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

                return recordCount > -1;
            }
        }
        #endregion

        public static bool InsertTables(T record, string qParentStatusUpdate = null)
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
                            if (!String.IsNullOrEmpty(qParentStatusUpdate))
                            {
                                dbContext.Database.ExecuteSqlCommand(qParentStatusUpdate);
                            }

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