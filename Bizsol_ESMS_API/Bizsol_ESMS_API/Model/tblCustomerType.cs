using Newtonsoft.Json;

namespace Bizsol_ESMS_API.Model
{
    public class tblCustomerType
    {
        public int Code { get; set; } = 0;
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public string DisplayName { get; set; }
        [JsonProperty("pANNo")]
        public string PANNo { get; set; }
        public string IsClient { get; set; }
        public string IsVendor { get; set; }
        public string ClientType { get; set; }
        public string? BrandMaster_Code { get; set; }
        public int? CreditDays { get; set; } = 0;
        public string? IsCreditDaysApplicable { get; set; }
        public string? IsCreditValueApplicable { get; set; }
        public decimal? CreditLimit { get; set; }
    }
}

