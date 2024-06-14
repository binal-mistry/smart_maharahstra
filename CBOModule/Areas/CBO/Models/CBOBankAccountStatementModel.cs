using System;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOBankAccountStatementModel
    {
        public int Id { get; set; }
        public string ActNo { get; set; }
        public string ActName { get; set; }
        public string ActTranDate { get; set; }
        public string Branch { get; set; }
        public string ChequeNo { get; set; }
        public string CrAmt { get; set; }
        public string DrAmt { get; set; }
        public string Balance { get; set; }
        public string BrName { get; set; }
        public string Zone { get; set; }
        public int MailMetaDataId { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
    }

    public class MailMetadata
    {
        public int Id { get; set; }
        public int MailUniqueId { get; set; }
        public string SenderEmail { get; set; }
        public DateTime MailDate { get; set; }
        public string Subject { get; set; }
        public bool IsActive { get; set; }
        //public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        //public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }

    public class CBOUserDetails
    {
        public string UserId { get; set; }
        public string CBOName { get; set; }
        public string CBOCode { get; set; }
        public string BankAccountNumber { get; set; }
    }

    public class CBOBankStatementModel
    {
        public string UserId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
