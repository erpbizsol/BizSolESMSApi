using Bizsol_ESMS_API.Model;

namespace Bizsol_ESMS_API.Interface
{
    public interface IGatePass
    {
        public abstract Task<IEnumerable<dynamic>> ShowGatePass(BizsolESMSConnectionDetails connection);
        public abstract Task<VM_GatePassList> ShowGatePassByCode(BizsolESMSConnectionDetails connection, int code);
        public abstract Task<dynamic> SaveGatePass(BizsolESMSConnectionDetails connection, VM_GatePass model);
        public abstract Task<dynamic> DeleteGatePass(BizsolESMSConnectionDetails connection, int code);
        public abstract Task<dynamic> VerifyGatePass(BizsolESMSConnectionDetails connection, int code);
        public abstract Task<IEnumerable<dynamic>> GetReturnTypeDropDown(BizsolESMSConnectionDetails connection);
        public abstract Task<IEnumerable<dynamic>> GetNatureDropDown(BizsolESMSConnectionDetails connection);
        public abstract Task<IEnumerable<dynamic>> GetNonStockItems(BizsolESMSConnectionDetails connection);
    }
}