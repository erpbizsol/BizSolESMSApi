using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Model;
using Dapper;
using MySql.Data.MySqlClient;
using Nancy.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Data;

namespace Bizsol_ESMS_API.Service
{
    public class GatePassService : IGatePass
    {
        private const string SpName = "USP_GatePass";

        public async Task<IEnumerable<dynamic>> ShowGatePass(BizsolESMSConnectionDetails connection)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "LOCATE");
            parameters.Add("p_Code", 0);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return (await conn.QueryAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure)).ToList();
        }

        public async Task<VM_GatePassList> ShowGatePassByCode(BizsolESMSConnectionDetails connection, int code)
        {
            VM_GatePassList model = new();
            var parameters = new Dictionary<string, object>
            {
                { "@p_Mode", "SHOWDATA" },
                { "@p_Code", code },
                { "@p_UserMaster_Code", connection.UserMaster_Code },
                { "@p_jsonData", "{}" },
                { "@p_jsonData1", "[]" }
            };
            var dataTables = await Task.Run(() => CommonFunctions.DataTableArrayExecuteSqlQueryWithParameter(
                connection.DefultMysqlTemp,
                "call USP_GatePass(@p_Mode,@p_Code,@p_UserMaster_Code,@p_jsonData,@p_jsonData1)",
                parameters,
                CommandType.Text
            ));
            model.GatePassMaster = dataTables.Count > 0 ? CommonFunctions.DatatableToDynamicList(dataTables[0]) : [];
            model.GatePassDetail = dataTables.Count > 1 ? CommonFunctions.DatatableToDynamicList(dataTables[1]) : [];
            return model;
        }

        public async Task<dynamic> SaveGatePass(BizsolESMSConnectionDetails connection, VM_GatePass model)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            var header = model?.GatePassMaster?.FirstOrDefault() ?? new tblGatePassMaster();
            var json = JsonConvert.SerializeObject(header, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver(),
                NullValueHandling = NullValueHandling.Include
            });
            var json1 = new JavaScriptSerializer().Serialize(model?.GatePassDetail ?? []);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "SAVE");
            parameters.Add("p_Code", header.Code);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", json);
            parameters.Add("p_jsonData1", json1);
            return await conn.QueryFirstOrDefaultAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> DeleteGatePass(BizsolESMSConnectionDetails connection, int code)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "DELETE");
            parameters.Add("p_Code", code);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return await conn.QueryFirstOrDefaultAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> VerifyGatePass(BizsolESMSConnectionDetails connection, int code)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "VERIFY");
            parameters.Add("p_Code", code);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return await conn.QueryFirstOrDefaultAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetReturnTypeDropDown(BizsolESMSConnectionDetails connection)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "DROPDOWN_RETURN");
            parameters.Add("p_Code", 0);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return (await conn.QueryAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure)).ToList();
        }

        public async Task<IEnumerable<dynamic>> GetNatureDropDown(BizsolESMSConnectionDetails connection)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "DROPDOWN_NATURE");
            parameters.Add("p_Code", 0);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return (await conn.QueryAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure)).ToList();
        }

        public async Task<IEnumerable<dynamic>> GetNonStockItems(BizsolESMSConnectionDetails connection)
        {
            using IDbConnection conn = new MySqlConnection(connection.DefultMysqlTemp);
            DynamicParameters parameters = new();
            parameters.Add("p_Mode", "NONSTOCK_ITEMS");
            parameters.Add("p_Code", 0);
            parameters.Add("p_UserMaster_Code", connection.UserMaster_Code);
            parameters.Add("p_jsonData", "{}");
            parameters.Add("p_jsonData1", "[]");
            return (await conn.QueryAsync<dynamic>(SpName, parameters, commandType: CommandType.StoredProcedure)).ToList();
        }
    }
}