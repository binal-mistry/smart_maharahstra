using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ReportWizardModel
    {
        public int chk { get; set; }
        public string formid { get; set; }
        public string cboname { get; set; }
        public string columnlst { get; set; }
        public string district { get; set; }
        public string columntype { get; set; }
        public string selectedtable { get; set; }
        public  string filtercolumn { get; set; }
        public  string filteroperator { get; set; }
        public List<table_lst> table_lst { get; set; }
        public string filtervalue { get; set; }
    }
    public class table_lst
    {
        public string name { get; set; }
    }
}
