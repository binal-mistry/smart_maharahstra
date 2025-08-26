using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProgressReportModel
    {
        public int? id { get; set; }
        public string cboNumber { get; set; }
        public string UserId { get; set; }
        public int? tenderid { get; set; }
        public int? worktypeid { get; set; }
        public string worktypename { get; set; }
        public string percentageworkcomplete { get; set; }
        public string tendername { get; set; }
        public string workdescription { get; set; }
        public string progressdate { get; set; }
        public string workcompleteid { get; set; }
        public string workfilename { get; set; }
        public List<dynamic> workfilenames { get; set; }
        public string remark { get; set; }
        public string amount { get; set; }
        public string date { get; set; }
        public string billdetailremark { get; set; }
        public string billdetailfilename { get; set; }
        public string mbrecordfilename { get; set; }
        public int? check { get; set; }
        public string latlong { get; set; }
        public List<dynamic> latlongs { get; set; }
        public string imagesize { get; set; }
        public List<dynamic> imagesizes { get; set; }
        public List<ProgressReportBillDetailModel> ProgressReportBillDetail { get; set; }
        //public List<dynamic> ProgressReportBillDetailApp { get; set; }
        public string workingdrawing { get; set; }
        public List<dynamic> workingdrawingfilenames { get; set; }
        public string sanctionestimatecopy { get; set; }
        public List<dynamic> sanctionestimatecopynames { get; set; }
        public string l1contractBOQ { get; set; }
        public List<dynamic> l1contractBOQfilenames { get; set; }
        public string workingdrawingfilesize { get; set; }
        public List<dynamic> workingdrawingfilesizes { get; set; }
        public string sanctionestimatecopyfilesize { get; set; }
        public List<dynamic> sanctionestimatecopyfilesizes { get; set; }
        public string l1contractboqfilesize { get; set; }
        public List<dynamic> l1contractboqfilesizes { get; set; }
        public string vilagename { get; set; }
        public List<dynamic> vilagenames { get; set; }
        public string dateandtime { get; set; }
        public List<dynamic> dateandtimes { get; set; }
        public bool israbill { get; set; }
    }
    public class ProgressReportBillDetailModel
    {
        public int? id { get; set; }
        public decimal? firstamount { get; set; }
        public decimal? secondamount { get; set; }
        public decimal? thirdamount { get; set; }
        public decimal? fourthamount { get; set; }
        public decimal? finalamount { get; set; }
        public decimal? totalexpediture { get; set; }
        public string firstdate { get; set; }
        public string seconddate { get; set; }
        public string thirddate { get; set; }
        public string fourthdate { get; set; }
        public string finaldate { get; set; }
        public string firstremark { get; set; }
        public string secondremark { get; set; }
        public string thirdremark { get; set; }
        public string fourthremark { get; set; }
        public string finalremark { get; set; }
        public string firstfilename { get; set; }
        public string secondfilename { get; set; }
        public string thirdfilename { get; set; }
        public string fourthfilename { get; set; }
        public string finalfilename { get; set; }
        public string mbrecordfilename { get; set; }
        //public decimal? firstlatitude { get; set; }
        //public decimal? firstlongitude { get; set; }
        //public decimal? secondlatitude { get; set; }
        //public decimal? secondlongitude { get; set; }
        //public decimal? thirdlatitude { get; set; }
        //public decimal? thirdlongitude { get; set; }
        //public decimal? fourthlatitude { get; set; }
        //public decimal? fourthlongitude { get; set; }
        //public decimal? mbrecordlatitude { get; set; }
        //public decimal? mbrecordlongitude { get; set; }
        //public decimal? finallatitude { get; set; }
        //public decimal? finallongitude { get; set; }
        public string firstfilesize { get; set; }
        public string secondfilesize { get; set; }
        public string thirdfilesize { get; set; }
        public string fourthfilesize { get; set; }
        public string mbrecordfilesize { get; set; }
        public string finalfilesize { get; set; }
    }
    public class ProgressReportBillDetailModel1
    {
        public int? id { get; set; }
        public int? firstamount { get; set; }
        public string firstdate { get; set; }
        public string firstremark { get; set; }
        public string firstfilename { get; set; }
    }
    public class ProgressReportBillDetailModel2
    {
        public int? id { get; set; }
        public int? secondamount { get; set; }
        public string seconddate { get; set; }
        public string secondremark { get; set; }
        public string secondfilename { get; set; }
    }
    public class ProgressReportBillDetailModel3
    {
        public int? id { get; set; }
        public int? thirdamount { get; set; }
        public string thirddate { get; set; }
        public string thirdremark { get; set; }
        public string thirdfilename { get; set; }
    }
    public class ProgressReportBillDetailModel4
    {
        public int? id { get; set; }
        public int? fourthamount { get; set; }
        public string fourthdate { get; set; }
        public string fourthremark { get; set; }
        public string fourthfilename { get; set; }
    }
    public class ProgressReportBillDetailModel5
    {
        public int? id { get; set; }
        public int? finalamount { get; set; }
        public string finaldate { get; set; }
        public string finalremark { get; set; }
        public string finalfilename { get; set; }
    }
    public class ProgressReportBillDetailModel6
    {
        public int? id { get; set; }
        public string mbrecordfilename { get; set; }
    }
}
