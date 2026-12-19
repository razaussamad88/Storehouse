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
        // Vendor Invoice
        public static IEnumerable<vwVendorInvoice> GetVIRecord(int key, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwVendorInvoice> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorInvoice;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    if (key > 0)
                    {
                        list = (from x in _context
                                where x.PK_VendorInvoiceID == key
                                select x)
                                .AsNoTracking()
                                .ToList();

                        totalRecord = (from x in _context
                                       where x.PK_VendorInvoiceID == key
                                       select x).Count();
                    }
                    else
                    {
                        list = (from x in _context
                                orderby x.UpdatedOn descending, x.ReceivedDate descending
                                select x)
                                .AsNoTracking()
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

        public static IEnumerable<vwVendorInvoiceDetail> GetVIDetailRecord(int key, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwVendorInvoiceDetail> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwVendorInvoiceDetail;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    list = (from x in _context
                            where x.FK_VendorInvoiceID == key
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

        public static bool UpdateTables(VendorInvoice newRecord, bool includingChilds = true, string qParentStatusUpdate = null)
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

                        if (includingChilds)
                        {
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
                        }

                        lock (locker)
                        {
                            //if (Callback != null)
                            //{
                            //    dbContext.Database.ExecuteSqlCommand(Callback());
                            //}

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
            }

            return recordCount > -1;
        }
    }
}
