namespace Bizsol_ESMS_API.Model
{
    public class tblGatePassMaster
    {
        public int Code { get; set; }
        public string? IssueDate { get; set; }
        public string? ReturnType { get; set; }
        public string? Nature { get; set; }
        public int AccountMaster_Code { get; set; }
        public string? IsManualPartyName { get; set; }
        public string? PartyName { get; set; }
        public int WarehouseMaster_Code { get; set; }
        public string? PersonName { get; set; }
        public string? MobileNo { get; set; }
        public string? Remarks { get; set; }
        public string? TransporterName { get; set; }
        public string? VehicleNo { get; set; }
        public string? GRNo { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class tblGatePassDetail
    {
        public int ItemMaster_Code { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal MRP { get; set; }
        public decimal Value { get; set; }
    }

    public class VM_GatePass
    {
        public IEnumerable<tblGatePassMaster> GatePassMaster { get; set; } = [];
        public IEnumerable<tblGatePassDetail> GatePassDetail { get; set; } = [];
    }

    public class VM_GatePassList
    {
        public IEnumerable<dynamic> GatePassMaster { get; set; } = [];
        public IEnumerable<dynamic> GatePassDetail { get; set; } = [];
    }
}