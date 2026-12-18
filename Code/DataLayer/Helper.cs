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
    public class ComboItem
    {
        public int Id { get; set; }
        public string Code { get; set; }
    }

    public abstract class ComboHelper : RepositoryManager
    {
        public static IEnumerable<ComboItem> GetComboList(string objType, Enumerations.EDocumentStatus docStatus = Enumerations.EDocumentStatus.None)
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
                            list = (from x in dbContext.Supplier
                                    where x.IsActive == true
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_SupplierID
                                    }).ToList();
                            break;

                        case "GoodsReceiptNote":
                            list = (from x in dbContext.GoodsReceiptNote
                                    where (docStatus == Enumerations.EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_GoodsReceiptNoteID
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
                                    where (docStatus == Enumerations.EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_PurchaseReturnID
                                    }).ToList();
                            break;

                        case "VendorInvoice":
                            list = (from x in dbContext.VendorInvoice
                                    where (docStatus == Enumerations.EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
                                    select new ComboItem
                                    {
                                        Code = x.Code,
                                        Id = x.PK_VendorInvoiceID
                                    }).ToList();
                            break;

                        case "VendorOrder":
                            list = (from x in dbContext.VendorOrder
                                    where (docStatus == Enumerations.EDocumentStatus.None) || (x.EnmDocStatus == (int)docStatus)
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
                            where x.FK_EnumerationID == enumId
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
}