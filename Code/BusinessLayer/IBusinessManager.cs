using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BusinessLayer
{
    public interface IBusinessManager
    {
        // for insert PrimaryKey is always 0
        void SaveRecord(FormCollection formData);

        object GetRecord(string recordKeyJson);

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

    public abstract class BusinessManager<T>
    {
        protected const int PAGE_SIZE = 10;

        public BusinessManager()
        { }

        protected virtual T Create(object form)
        {
            return default(T);
        }
    }
}