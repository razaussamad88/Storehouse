using Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repository
{
    public abstract partial class SupplierRepository : RepositoryManager
    {
        // Vendor Order
        public static IEnumerable<vwVendorOrder> GetVORecord(int key, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwVendorOrder> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorOrder;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    if (key > 0)
                    {
                        list = (from x in _context
                                where x.PK_VendorOrderID == key
                                select x)
                                .AsNoTracking()
                                //.OrderBy(x => x.PK_VendorOrderID)
                                //.Skip(skipRecord)
                                //.Take(Global.DEFAULT_PAGE_SIZE)
                                .ToList();

                        totalRecord = (from x in _context
                                       where x.PK_VendorOrderID == key
                                       select x).Count();
                    }
                    else
                    {
                        list = (from x in _context
                                orderby x.UpdatedOn descending, x.IssueDate descending
                                select x)
                                .AsNoTracking()
                                //.OrderBy(x => x.PK_VendorOrderID)
                                //.Skip(skipRecord)
                                //.Take(Global.DEFAULT_PAGE_SIZE)
                                .ToList();

                        totalRecord = (from x in _context
                                       select x).Count();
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

        public static IEnumerable<vwVendorOrderDetail> GetVODetailRecord(int key, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwVendorOrderDetail> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorOrderDetail;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    list = (from x in _context
                            where x.FK_VendorOrderID == key
                            select x)
                            .AsNoTracking()
                            .DefaultIfEmpty()
                            .ToList();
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

        public static bool UpdateTables(VendorOrder newRecord, bool includingChilds = true)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        EFTrick(dbContext);

                        VendorOrder oldRecord = dbContext.VendorOrder.Include("VendorOrderDetail")
                            .Single(c => c.PK_VendorOrderID == newRecord.PK_VendorOrderID);

                        dbContext.Entry(oldRecord).CurrentValues.SetValues(newRecord);

                        if (includingChilds)
                        {
                            newRecord.VendorOrderDetail.ToList().ForEach(newRecordItem =>
                            {
                                var oldRecordItem = oldRecord.VendorOrderDetail
                                    .SingleOrDefault(
                                        s => s.FK_VendorOrderID == newRecordItem.FK_VendorOrderID &&
                                        s.FK_ProductID == newRecordItem.FK_ProductID
                                     );

                                if (oldRecordItem != null)
                                {
                                    // Update subFoos that are in the newFoo.SubFoo collection
                                    dbContext.Entry(oldRecordItem).CurrentValues.SetValues(newRecordItem);
                                }
                                else
                                {
                                    // Insert subFoos into the database that are not
                                    // in the dbFoo.subFoo collection
                                    dbContext.Set<VendorOrderDetail>().Add(newRecordItem);
                                }
                            });
                        }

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
            }

            return recordCount > -1;
        }
    }
}
