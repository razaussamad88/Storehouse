using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repository
{
    public abstract class SupplierRepository : RepositoryManager
    {
        #region Vendor Order
        public static IEnumerable<vwVendorOrder> GetVORecord(int key)
        {
            IEnumerable<vwVendorOrder> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorOrder;

                    if (key > 0)
                    {
                        list = (from x in _context
                                where x.PK_VendorOrderID == key
                                select x).ToList<vwVendorOrder>();
                    }
                    else
                    {
                        list = (from x in _context
                                select x)
                                .OrderBy(x => x.Code)
                                .Take(PAGE_SIZE)
                                .ToList<vwVendorOrder>();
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

        public static IEnumerable<vwVendorOrderDetail> GetVODRecord(int key, uint pageSize = PAGE_SIZE, uint startingPageIndex = 0)
        {
            IEnumerable<vwVendorOrderDetail> list = null;
            int recordCount = (int)(startingPageIndex * pageSize);

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    var _context = dbContext.vwVendorOrderDetail;

                    if (recordCount > 0)
                    {
                        list = (from x in _context
                                where x.FK_VendorOrderID == key
                                select x)
                                .OrderBy(x => x.ProductFullName)
                                .Take((int)pageSize)
                                .Skip(recordCount)
                                .ToList<vwVendorOrderDetail>();
                    }
                    else
                    {
                        list = (from x in _context
                                where x.FK_VendorOrderID == key
                                select x)
                                .OrderBy(x => x.ProductFullName)
                                .Take(PAGE_SIZE)
                                .ToList<vwVendorOrderDetail>();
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
        #endregion



        #region Vendor Invoice
        public static IEnumerable<vwVendorInvoice> GetVIRecord(int key)
        {
            IEnumerable<vwVendorInvoice> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorInvoice;

                    if (key > 0)
                    {
                        list = (from x in _context
                                where x.PK_VendorInvoiceID == key
                                select x).ToList();
                    }
                    else
                    {
                        list = (from x in _context
                                select x)
                                .OrderBy(x => x.Code)
                                .Take(PAGE_SIZE)
                                .ToList();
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

        public static IEnumerable<vwVendorInvoiceDetail> GetVIDRecord(int key, uint pageSize = PAGE_SIZE, uint startingPageIndex = 0)
        {
            IEnumerable<vwVendorInvoiceDetail> list = null;
            int recordCount = (int)(startingPageIndex * pageSize);

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    var _context = dbContext.vwVendorInvoiceDetail;

                    if (recordCount > 0)
                    {
                        list = (from x in _context
                                where x.FK_VendorInvoiceID == key
                                select x)
                                .OrderBy(x => x.ProductFullName)
                                .Take((int)pageSize)
                                .Skip(recordCount)
                                .ToList();
                    }
                    else
                    {
                        list = (from x in _context
                                where x.FK_VendorInvoiceID == key
                                select x)
                                .OrderBy(x => x.ProductFullName)
                                .Take(PAGE_SIZE)
                                .ToList();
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

        public static bool UpdateTables(VendorInvoice newRecord)
        {
            int recordCount = -1;

            using (SystemContext dbContext = new SystemContext())
            {
                using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        EFTrick(dbContext);

                        VendorInvoice oldRecord = dbContext.VendorInvoice.Include("VendorInvoiceDetail")
                            .Single(c => c.PK_VendorInvoiceID == newRecord.PK_VendorInvoiceID);

                        dbContext.Entry(oldRecord).CurrentValues.SetValues(newRecord);

                        newRecord.VendorInvoiceDetail.ToList().ForEach(newRecordItem =>
                        {
                            var oldRecordItem = oldRecord.VendorInvoiceDetail
                                .SingleOrDefault(
                                    s => s.FK_VendorInvoiceID == newRecordItem.FK_VendorInvoiceID &&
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
                                dbContext.Set<VendorInvoiceDetail>().Add(newRecordItem);
                            }
                        });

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
        #endregion
    }
}
