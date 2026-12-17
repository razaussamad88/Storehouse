using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface IBusinessManager<T>
        where T : class
    {
        T Create();

        bool GetRecord(params object[] keys);

        bool GetAllRecords();

        bool UpdateRecord(T record);

        bool SaveRecord(T record);
    }
}
