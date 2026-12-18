using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BusinessLayer
{
    public abstract class BusinessManager<T>
    {
        private static DocumentManager _mDocumentManager;
        private static object locker = new object();
        protected const int PAGE_SIZE = Global.DEFAULT_PAGE_SIZE;

        protected DocumentManager DocumentManager
        {
            get
            {
                lock (locker)
                {
                    if (_mDocumentManager == null)
                        _mDocumentManager = new DocumentManager();
                }

                return _mDocumentManager;
            }
        }

        public BusinessManager()
        { }

        protected virtual T Create(object form)
        {
            return default(T);
        }

        protected void DoProcess(T receiverObj, int status)
        {
            // Create receiver, command, and invoker
            //Receiver receiver = new Receiver();
            Command<T> command = null;
            Enumerations.EDocumentStatus docStatus =
                (Enumerations.EDocumentStatus)
                System.Enum.Parse(typeof(Enumerations.EDocumentStatus), status.ToString());

            switch (docStatus)
            {
                case Enumerations.EDocumentStatus.Issued:
                    command = new IssueCommmand<T>(receiverObj);
                    break;
            }

            Invoker<T> invoker = new Invoker<T>();

            // Set and execute command
            invoker.SetCommand(command);
            invoker.ExecuteCommand();
        }
    }
}