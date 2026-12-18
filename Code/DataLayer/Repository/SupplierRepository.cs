using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repository
{
    public abstract class SupplierRepository : RepositoryManager
    {
        public static IEnumerable<vwVendorOrderDetail> GetRecord(int key)
        {
            IEnumerable<vwVendorOrderDetail> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);

                    list = (from x in dbContext.vwVendorOrderDetail
                            where x.PK_VendorOrderID == key
                            select x).ToList<vwVendorOrderDetail>();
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

        public static bool UpdateTables(VendorOrder record, bool isUpdate = false)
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
                            .Single(c => c.PK_VendorOrderID == record.PK_VendorOrderID);

                        dbContext.Entry(oldRecord).CurrentValues.SetValues(record);

                        record.VendorOrderDetail.ToList().ForEach(newRecordItem =>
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
