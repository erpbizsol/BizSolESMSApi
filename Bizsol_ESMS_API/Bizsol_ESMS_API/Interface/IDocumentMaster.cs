using Bizsol_ESMS_API.Model;

namespace Bizsol_ESMS_API.Interface
{
    public interface IDocumentMaster
    {
        public abstract Task<IEnumerable<dynamic>> GetAllDocument(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode);
        public abstract Task<spOutputParameter> SaveDocument(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, IEnumerable<TY_DocumentMaster> DocumentMaster, int UserMaster_Code);
        public abstract Task<spOutputParameter> DeleteDocumentMaster(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, int Code, int UserMaster_Code, string ReasonForDelete);
        public abstract Task<spOutputParameter> DeleteAllAttachment(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode);
        public abstract Task<List<Dictionary<string, object>>> ShowDocument(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, int DocumentMaster_Code);
        public abstract Task<List<Dictionary<string, object>>> DownloadAllAttachment(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode);
    }
}
