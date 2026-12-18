using Common;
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
        [Obsolete]
        void SaveRecord(FormCollection formData);

        void SaveRecord(object jsonFormData);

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
}