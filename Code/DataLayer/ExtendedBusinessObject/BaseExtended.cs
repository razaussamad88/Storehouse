using Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataLayer
{
    public abstract class BaseExtended
    {

    }

    public abstract class BaseExtended<T> : BaseExtended
    {
        public Type ObjectType = typeof(T);

        private Dictionary<string, dynamic> _mHiddenField = new Dictionary<string, dynamic>();

        public Dictionary<string, dynamic> HiddenField { get { return _mHiddenField; } }

        public void MarkHiddenField()
        {
            var x = this.GetType().GetProperties();

            foreach (var i in x)
            {
                if ((i.Name.ToUpper().StartsWith("FK") || i.Name.ToUpper().StartsWith("PK") || i.Name.ToUpper().Equals("CODE"))
                    && !i.Name.ToUpper().Equals("FK_MESSAGETEMPLATEID"))
                {
                    _mHiddenField.Add(i.Name, i.GetValue(this, null));
                }

            }
        }
    }
}
