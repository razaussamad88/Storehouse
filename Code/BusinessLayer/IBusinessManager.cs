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
        void SaveRecord(object formData, bool isJSON = false);

        object GetRecord(string recordKeyJson);

        IEnumerable<object> ListRecords();

        IEnumerable<object> SearchRecords(object record);
    }
}