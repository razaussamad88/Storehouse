using Common;
using DataLayer;
using System;

namespace BusinessLayer
{
    /// <summary>
    /// Where T : GRN, VO, VI, PS, PR, etc...
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DocumentManager
    {
        public DocumentManager()
        {

        }

        public bool Issue<TEntity>(TEntity document)
        {
            ECodeType docCode = (ECodeType)(Enum.Parse(typeof(ECodeType), typeof(TEntity).Name));

            switch (docCode)
            {
                case ECodeType.GoodsReceiptNote:
                    // validate GRN issue pre-reqs
                    // issue GRN
                    GoodsReceiptNote grn = document as GoodsReceiptNote;
                    grn.EnmDocStatus = (int)Enumerations.EDocumentStatus.Issued;
                    grn.IssuedDate = DateTime.Now;
                    grn.FK_IssuedBy = 1;
                    break;

                case ECodeType.VendorOrder:
                    // validate VendorOrder issue pre-reqs
                    // issue VendorOrder
                    VendorOrder vo = document as VendorOrder;
                    vo.EnmDocStatus = (int)Enumerations.EDocumentStatus.Issued;
                    vo.IssueDate = DateTime.Now;
                    vo.FK_IssuedBy = 1;
                    break;

                case ECodeType.PurchaseReturn:
                    // validate PurchaseReturn issue pre-reqs
                    // issue PurchaseReturn
                    PurchaseReturn pr = document as PurchaseReturn;
                    pr.EnmDocStatus = (int)Enumerations.EDocumentStatus.Issued;
                    pr.IssuedDate = DateTime.Now;
                    pr.FK_IssuedBy = 1;
                    break;

                case ECodeType.PurchaseReturnPaymentSlip:
                // validate PurchaseReturnPaymentSlip issue pre-reqs
                // issue PurchaseReturnPaymentSlip

                case ECodeType.GoodsReceivedPaymentSlip:
                    GoodsReceivedPaymentSlip grps = document as GoodsReceivedPaymentSlip;
                    grps.EnmDocStatus = (int)Enumerations.EDocumentStatus.Issued;
                    grps.IssuedDate = DateTime.Now;
                    grps.FK_IssuedBy = 1;
                    break;

                default:
                    return false;
            }

            return true;
        }

        public bool Receive<TEntity>(TEntity document)
        {
            ECodeType docCode = (ECodeType)(Enum.Parse(typeof(ECodeType), typeof(TEntity).Name));

            switch (docCode)
            {
                case ECodeType.VendorInvoice:
                    VendorInvoice obj = document as VendorInvoice;
                    obj.EnmDocStatus = (int)Enumerations.EDocumentStatus.Received;
                    obj.ReceivedDate = DateTime.Now;
                    obj.FK_ReceivedBy = 1;
                    break;

                default:
                    return false;
            }

            return true;
        }

        public bool Cancel<TEntity>(TEntity document)
        {
            ECodeType docCode = (ECodeType)(Enum.Parse(typeof(ECodeType), typeof(TEntity).Name));

            switch (docCode)
            {
                case ECodeType.GoodsReceiptNote:
                    // validate GRN cancel pre-reqs
                    // cancel GRN
                    break;

                case ECodeType.VendorOrder:
                    // validate VendorOrder cancel pre-reqs
                    // cancel VendorOrder
                    break;

                default:
                    return false;
            }

            return true;
        }

        public bool Return<TEntity>(TEntity document)
        {
            ECodeType docCode = (ECodeType)(Enum.Parse(typeof(ECodeType), typeof(TEntity).Name));

            switch (docCode)
            {
                default:
                    return false;
            }

            return true;
        }

        public bool Close<TEntity>(TEntity document)
        {
            ECodeType docCode = (ECodeType)(Enum.Parse(typeof(ECodeType), typeof(TEntity).Name));

            switch (docCode)
            {
                default:
                    return false;
            }

            return true;
        }
    }



    // Command Design Pattern .... Temp
    public abstract class Command<T>
    {
        protected T receiver;

        public Command(T receiver)
        {
            this.receiver = receiver;
        }

        public abstract void Execute();
    }

    public class IssueCommmand<T> : Command<T>
    {
        public IssueCommmand(T receiver) : base(receiver) { }

        public override void Execute()
        {
            string recevierType = this.receiver.GetType().Name;
            switch (recevierType.ToUpper())
            {
                case "SUPPLIER":
                    break;
            }
        }
    }

    public class CancelCommand<T> : Command<T>
    {
        public CancelCommand(T receiver) : base(receiver) { }

        public override void Execute()
        {
            string recevierType = this.receiver.GetType().Name;
            switch (recevierType.ToUpper())
            {
                case "SUPPLIER":
                    break;
            }
        }
    }

    public class ReturnCommand<T> : Command<T>
    {
        public ReturnCommand(T receiver) : base(receiver) { }

        public override void Execute()
        {
            string recevierType = this.receiver.GetType().Name;
            switch (recevierType.ToUpper())
            {
                case "SUPPLIER":
                    break;
            }
        }
    }

    public class CloseCommand<T> : Command<T>
    {
        public CloseCommand(T receiver) : base(receiver) { }

        public override void Execute()
        {
            string recevierType = this.receiver.GetType().Name;
            switch (recevierType.ToUpper())
            {
                case "SUPPLIER":
                    break;
            }
        }
    }

    public class CompleteCommand<T> : Command<T>
    {
        public CompleteCommand(T receiver) : base(receiver) { }

        public override void Execute()
        {
            string recevierType = this.receiver.GetType().Name;
            switch (recevierType.ToUpper())
            {
                case "SUPPLIER":
                    break;
            }
        }
    }

    public class Invoker<T>
    {
        private Command<T> _command;

        public void SetCommand(Command<T> command)
        {
            this._command = command;
        }

        public void ExecuteCommand()
        {
            _command.Execute();
        }
    }
}