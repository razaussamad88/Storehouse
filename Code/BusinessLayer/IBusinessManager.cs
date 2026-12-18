using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface IBusinessManager
    {
        bool SaveRecord(object record);

        bool EditRecord(object record);

        IEnumerable<object> ListRecords();

        IEnumerable<object> SearchRecords(object record);

        /// <summary>
        /// Document Issue to Supplier / Customer
        /// </summary>
        /// <param name="obj">Any Document / Slip object (i.e. GRN, VO, VI, PS, etc)</param>
        /// <returns></returns>
        bool IssueDocument(object record);

        /// <summary>
        /// Document Submit to Inventory
        /// </summary>
        /// <param name="obj">Any Document / Slip object (i.e. GRN, VO, VI, PS, etc)</param>
        /// <returns></returns>
        bool SubmitDocument(object record);
    }

    public abstract class BusinessManager
    {
        protected const int PAGE_SIZE = 10;

        public BusinessManager()
        { }
    }
}
