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
        // GRPaymentSlip

        public static IEnumerable<vwGoodsReceivedPaymentSlip> GetGRPSRecord(int key, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwGoodsReceivedPaymentSlip> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwGoodsReceivedPaymentSlip;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    if (key > 0)
                    {
                        list = (from x in _context
                                where x.PK_GoodsReceivedPaymentSlipID == key
                                select x)
                                .AsNoTracking()
                                .ToList();

                        totalRecord = (from x in _context
                                       where x.PK_GoodsReceivedPaymentSlipID == key
                                       select x).Count();
                    }
                    else
                    {
                        list = (from x in _context
                                orderby x.UpdatedOn descending, x.IssuedDate descending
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

        public static IEnumerable<vwGoodsReceivedPaymentSlipDetail> GetGRPSDetailRecord(int parentkey, int pageIndex, out int totalRecord)
        {
            IEnumerable<vwGoodsReceivedPaymentSlipDetail> list = null;

            using (SystemContext dbContext = new SystemContext())
            {
                try
                {
                    EFTrick(dbContext);
                    var _context = dbContext.vwGoodsReceivedPaymentSlipDetail;
                    int skipRecord = pageIndex * Global.DEFAULT_PAGE_SIZE;
                    totalRecord = 0;

                    list = (from x in _context
                            where x.PK_GoodsReceivedPaymentSlipID == parentkey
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
    }
}
