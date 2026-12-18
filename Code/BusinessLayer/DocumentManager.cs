using Common;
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

        public bool Issue<T>(T document)
        {
            ECodeType docCode = GetDocType(document);

            switch (docCode)
            {
                case ECodeType.GRN:
                    // validate GRN issue pre-reqs
                    // issue GRN
                    break;

                case ECodeType.VendorOrder:
                    // validate VendorOrder issue pre-reqs
                    // issue VendorOrder
                    break;

                case ECodeType.PurchaseReturn:
                    // validate PurchaseReturn issue pre-reqs
                    // issue PurchaseReturn
                    break;

                case ECodeType.PurchaseReturnPaymentSlip:
                    // validate PurchaseReturnPaymentSlip issue pre-reqs
                    // issue PurchaseReturnPaymentSlip
                    break;
                default:
                    return false;
            }

            return true;
        }

        public bool Cancel<T>(T document)
        {
            ECodeType docCode = GetDocType(document);

            switch (docCode)
            {
                case ECodeType.GRN:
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

        public bool Return<T>(T document)
        {
            ECodeType docCode = GetDocType(document);

            switch (docCode)
            {
                default:
                    return false;
            }

            return true;
        }

        public bool Close<T>(T document)
        {
            ECodeType docCode = GetDocType(document);

            switch (docCode)
            {
                default:
                    return false;
            }

            return true;
        }

        private ECodeType GetDocType<T>(T document)
        {
            object docName = Enum.Parse(typeof(ECodeType), typeof(T).Name);
            ECodeType docCode = (ECodeType)docName;

            return docCode;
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