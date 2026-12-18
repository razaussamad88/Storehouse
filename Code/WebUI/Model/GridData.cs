using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Grid.Mvc.Ajax.GridExtensions;
using System.ComponentModel.DataAnnotations;

namespace Grid.Mvc.Demo.Models
{
    public class GridData
    {
        public AjaxGrid<GridDataRow> Grid { get; set; }

        public AjaxGrid<GridDataRow> Grid2 { get; set; }

        public AjaxGrid<GridDataRow> FilterableGrid { get; set; }

        public GridFilter GridFilter { get; set; }

        public GridData()
        {
            GridFilter = new GridFilter();
        }
    }


    public class GridDataRow
    {
        public string CarMake { get; set; }
        public string CarModel { get; set; }
        public uint Year { get; set; }
        public string Condition { get; set; }
    }

    public class GridFilter
    {
        [Required]
        public uint? Year { get; set; }

        public string CarMake { get; set; }
    }
}