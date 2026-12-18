
using GridMvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DejaVu.Common
{
    public class CustomGrid : Grid<object>
    {
        public CustomGrid(IQueryable<object> items) : base(items)
        {
            //Columns.Add(foo => foo.Title).Sortable(true);
            //Columns.Add(foo => foo.Description).Sortable(true);    

            EnablePaging = true;
            Pager.PageSize = 10;
        }

        //public void Add(IQueryable<TVendorOrder> items)
        //{
        //    Columns.Add(x=>);
        //}
    }
}