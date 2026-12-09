using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Model;
using Dapper;
using Microsoft.Graph.Models.IdentityGovernance;
using MySql.Data.MySqlClient;
using Nancy.Json;
using System.Data;
using System.Reflection.Emit;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace Bizsol_ESMS_API.Service
{
    public class OrderService : IOrder
    {

        string sp_name = "USP_OrderMaster";
        public async Task<IEnumerable<dynamic>> ShowOrderMaster(BizsolESMSConnectionDetails bizsolESMSConnectionDetails)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Mode", "LOCATE");
                parameters.Add("p_Code", 0);
                parameters.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                parameters.Add("p_jsonData", "{}");
                parameters.Add("p_jsonData1", "{}");
                parameters.Add("p_AccountName", "");
                parameters.Add("p_ItemName", "");
                var result = await conn.QueryAsync<dynamic>(sp_name, parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<VM_OrderMasterForShow> ShowOrderMasterByCode(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code)
        {

            VM_OrderMasterForShow vM_OrderMaster = new VM_OrderMasterForShow();
            var parameters = new Dictionary<string, object>
            {
                { "@p_Mode", "SHOWDATA" },
                { "@p_UserMaster_Code", 0 },
                { "@p_Code", Code },
                { "@p_jsonData", "{}" },
                { "@p_jsonData1", "{}" },
                { "@p_AccountName", "" },
                { "@p_ItemName", "" }
            };

            var dataTables = await Task.Run(() => CommonFunctions.DataTableArrayExecuteSqlQueryWithParameter(bizsolESMSConnectionDetails.DefultMysqlTemp,
                    "call USP_OrderMaster(@p_Mode,@p_UserMaster_Code,@p_Code,@p_jsonData, @p_jsonData1,@p_AccountName,@p_ItemName)",
                    parameters,
                    CommandType.Text
                ));
            vM_OrderMaster.OrderMaster = CommonFunctions.DatatableToDynamicList(dataTables[0]);
            vM_OrderMaster.OrderDetial = CommonFunctions.DatatableToDynamicList(dataTables[1]);
            return vM_OrderMaster;
        }
        public async Task<dynamic> DeleteOrderMaster(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code, int UserMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", Code);
                parameters.Add("p_UserMaster_Code", UserMaster_Code);
                parameters.Add("p_Mode", "DELETE");
                parameters.Add("p_jsonData", "{}");
                parameters.Add("p_jsonData1", "{}");
                parameters.Add("p_AccountName", "");
                parameters.Add("p_ItemName", "");
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> InsertOrderMaster(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, VM_OrderMaster vmOrderMaster, int UserMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(vmOrderMaster.OrderMaster);
                var json1 = new JavaScriptSerializer().Serialize(vmOrderMaster.OrderDetial);
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Code", vmOrderMaster.OrderMaster.FirstOrDefault().Code);
                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_UserMaster_Code", UserMaster_Code);
                parameters.Add("p_jsonData", json);
                parameters.Add("p_jsonData1", json1);
                parameters.Add("p_AccountName", "");
                parameters.Add("p_ItemName", "");
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> ClientWiseRate(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string ClientName, int ItemMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                ;
                parameters.Add("p_AccountName", ClientName);
                parameters.Add("p_ItemMaster_Code", ItemMaster_Code);
                var result = await conn.QueryAsync<dynamic>("USP_GetItemReate", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<dynamic> ImportOrder(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblImportOrder ImportOrder)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(ImportOrder.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_AccountName", ImportOrder.ClientName);
                parameters.Add("p_ClientType", ImportOrder.ClientType);
                parameters.Add("p_OrderNo", ImportOrder.OrderNo);
                parameters.Add("p_Remark", ImportOrder.Remark);
                parameters.Add("p_UserMaster_Code", ImportOrder.UserMaster_Code);
                parameters.Add("p_WarehouseMaster_Code", ImportOrder.WarehouseMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("UDF_ImportOrder", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ImportOrderForTemp(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblImportOrder ImportOrder)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(ImportOrder.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "GET");
                parameters.Add("p_AccountName", ImportOrder.ClientName);
                parameters.Add("p_ClientType", ImportOrder.ClientType);
                parameters.Add("p_OrderNo", ImportOrder.OrderNo);
                parameters.Add("p_Remark", ImportOrder.Remark);
                parameters.Add("p_UserMaster_Code", ImportOrder.UserMaster_Code);
                parameters.Add("p_WarehouseMaster_Code", ImportOrder.WarehouseMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryAsync<dynamic>("UDF_ImportOrder", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> ShowBoxNumber(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, string PickListNo)
        {
            using (IDbConnection conn = new
            MySqlConnection(_bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                string sp_name1 = "USP_BoxNo";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_PickListNo", PickListNo);
                var result = await conn.QueryAsync<dynamic>(sp_name1, parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();

            }
        }
        public async Task<IEnumerable<dynamic>> GetEmployeeList(BizsolESMSConnectionDetails _bizsolESMSConnectionDetails, int UserMaster_Code)
        {
            using (IDbConnection conn = new
            MySqlConnection(_bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                string sp_name1 = "USP_UserList";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_UserMaster_Code", UserMaster_Code);
                var result = await conn.QueryAsync<dynamic>(sp_name1, parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();

            }
        }
        public async Task<dynamic> ImportSalesReturn(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblSalesReturn SalesReturn)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(SalesReturn.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_AccountMaster_Code", SalesReturn.ClientMaster_Code);
                parameters.Add("p_ReasonMaster_Code", SalesReturn.ReasonMaster_Code);
                parameters.Add("p_OrderNo", SalesReturn.OrderNo);
                parameters.Add("p_UserMaster_Code", SalesReturn.UserMaster_Code);
                parameters.Add("p_WarehouseMaster_Code", SalesReturn.WarehouseMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("UDF_ImportSalesReturn", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ImportSalesReturnForTemp(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblSalesReturn SalesReturn)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(SalesReturn.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "GET");
                parameters.Add("p_AccountMaster_Code", SalesReturn.ClientMaster_Code);
                parameters.Add("p_ReasonMaster_Code", SalesReturn.ReasonMaster_Code);
                parameters.Add("p_OrderNo", SalesReturn.OrderNo);
                parameters.Add("p_UserMaster_Code", SalesReturn.UserMaster_Code);
                parameters.Add("p_WarehouseMaster_Code", SalesReturn.WarehouseMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryAsync<dynamic>("UDF_ImportSalesReturn", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> ShowSalesReturnMaster(BizsolESMSConnectionDetails bizsolESMSConnectionDetails)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "LOCATE");
                parameters.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                parameters.Add("p_ReasonMaster_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_SalesReturnMaster", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<IEnumerable<dynamic>> ShowSalesReturnMasterDetail(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Code", Code);
                parameters.Add("p_Mode", "GETSALERETURNITEM");
                parameters.Add("p_UserMaster_Code", 0);
                parameters.Add("p_ReasonMaster_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_SalesReturnMaster", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> SaveSalesReturnScanDetail(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblScanSalesReturn SalesReturn)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "SCAN");
                parameters.Add("p_Code", SalesReturn.Code);
                parameters.Add("p_ScanNo", SalesReturn.ScanNo);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_SaveScanSalesReturnMaster", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> UpdateReasonMaster_CodeInSaleReturn(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code, int ReasonMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "UPDATEREASON");
                parameters.Add("p_Code", Code);
                parameters.Add("p_UserMaster_Code", 0);
                parameters.Add("p_ReasonMaster_Code", ReasonMaster_Code);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_SalesReturnMaster", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ImportOpeningBalance(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblImportOpeningBalance OpeningBalance)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(OpeningBalance.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_WarehouseName", OpeningBalance.WarehouseName);
                parameters.Add("p_UserMaster_Code", OpeningBalance.UserMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_ImportItemOpeningBalance", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ImportOpeningBalanceForTemp(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblImportOpeningBalance OpeningBalance)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(OpeningBalance.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "GET");
                parameters.Add("p_WarehouseName", OpeningBalance.WarehouseName);
                parameters.Add("p_UserMaster_Code", OpeningBalance.UserMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryAsync<dynamic>("USP_ImportItemOpeningBalance", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> GetStockAuditList(BizsolESMSConnectionDetails bizsolESMSConnectionDetails)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "LOCATE");
                parameters.Add("p_Code", 0);
                parameters.Add("p_ScanNo", "");
                parameters.Add("p_UserMaster_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_GetStockAuditDetails", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> ScanStockAudit(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblStockAudit StockAudit)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", 0);
                parameters.Add("p_Mode", "SCAN");
                parameters.Add("p_ScanNo", StockAudit.ScanNo);
                parameters.Add("p_UserMaster_Code", StockAudit.UserMaster_Code);
                var result = await conn.QueryAsync<dynamic>("USP_GetStockAuditDetails", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> ManualStockAudit(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code, int UserMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", Code);
                parameters.Add("p_Mode", "COMPLETE");
                parameters.Add("p_ScanNo", "");
                parameters.Add("p_UserMaster_Code", UserMaster_Code);
                var result = await conn.QueryAsync<dynamic>("USP_GetStockAuditDetails", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> ImportTATReport(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblTATReport TATReport)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(TATReport.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_Date", TATReport.Date.Trim());
                parameters.Add("p_IsCheck", TATReport.IsCheck);
                parameters.Add("p_UserMaster_Code", TATReport.UserMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_ImportTATReport", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ImportTATReportForTemp(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblTATReport TATReport)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var json = new JavaScriptSerializer().Serialize(TATReport.JsonData);
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "GET");
                parameters.Add("p_Date", TATReport.Date);
                parameters.Add("p_IsCheck", TATReport.IsCheck);
                parameters.Add("p_UserMaster_Code", TATReport.UserMaster_Code);
                parameters.Add("p_jsonData", json);

                var result = await conn.QueryAsync<dynamic>("USP_ImportTATReport", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTATReportList(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string Month, string Year, string Type)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", Type.Trim());
                parameters.Add("p_Code", 0);
                parameters.Add("p_POD", "");
                parameters.Add("p_VehicleNo", "");
                parameters.Add("p_DispatchedDate", "");
                parameters.Add("p_Redispatch", "");
                parameters.Add("p_Remark", "");
                parameters.Add("p_Month", Month.Trim());
                parameters.Add("p_Year", Year.Trim());
                parameters.Add("p_UserMaster_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_GetTATReport", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> SaveTATDetails(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblSaveTATMaster TATMaster)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Mode", "SAVE");
                parameters.Add("p_Code", TATMaster.Code);
                parameters.Add("p_POD", TATMaster.POD);
                parameters.Add("p_VehicleNo", TATMaster.VehicleNo.Trim());
                parameters.Add("p_DispatchedDate", TATMaster.DispatchedDate.Trim());
                parameters.Add("p_Redispatch", TATMaster.Redispatch);
                parameters.Add("p_Remark", TATMaster.Remark.Trim());
                parameters.Add("p_Month", "");
                parameters.Add("p_Year", "");
                parameters.Add("p_UserMaster_Code", TATMaster.UserMaster_Code);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_GetTATReport", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> ShowItemDetailsOnScan(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblScanSalesReturn SalesReturn)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", SalesReturn.Code);
                parameters.Add("p_ScanNo", SalesReturn.ScanNo);

                var result = await conn.QueryAsync<dynamic>("USP_GetItemDetailsOnScan", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> SaveManualSalesReturn(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblManualSalesReturn model)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "SCAN");
                parameters.Add("p_SalesreturnMaster_Code", model.Code);
                parameters.Add("p_AccountMasterCode", model.ClientMasterCode);
                parameters.Add("p_ScanNo", model.ScanNo);
                parameters.Add("p_UserMaster_Code", model.UserMaster_Code);
                parameters.Add("p_WarehouseMaster_Code", model.WarehouseMaster_Code);
                parameters.Add("p_ReasonMaster_Code", model.ReasonMaster_Code);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_SaveScanSalesreturn", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<dynamic>> GetSalesData(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int p_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Code", p_Code);
                var result = await conn.QueryAsync<dynamic>("USP_GetSalesReturnDatabyOrderNo", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<IEnumerable<dynamic>> GetSalesDispatchData(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("p_Code", Code);
                var result = await conn.QueryAsync<dynamic>("USP_GetSalesDispatchData", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<dynamic> UpdateSalesUPIID(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string UPIID)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_UPIID", UPIID);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_UpdateSalesUPIID", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> UpdateSalesUPIIDAll(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Code", Code);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_UpdateSalesUPIIDAll", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> StartDispatchOrderNo(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int ScanBy, int OrderMasterCode, int ClientMasterCode, string UPIIds = null, int WarehouseMaster_Code = 0, int ReasonMaster_Code = 0)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_AccountMaster_Code", ClientMasterCode);
                parameters.Add("p_OrderMaster_Code", OrderMasterCode);
                parameters.Add("p_ReasonMaster_Code", ReasonMaster_Code);
                parameters.Add("p_EntryType", "IMPORT");
                parameters.Add("p_CreatedBy", ScanBy);
                parameters.Add("p_UPI_IDs", string.IsNullOrWhiteSpace(UPIIds) ? null : UPIIds.Trim());
                parameters.Add("p_WarehouseMaster_Code", WarehouseMaster_Code);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_InsertSalesReturnFromDispatch", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> GetOrderConformationList(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string FromDate, string ToDate)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "Locate");
                parameters.Add("p_FromDate", FromDate);
                parameters.Add("p_ToDate", ToDate);
                var result = await conn.QueryAsync<dynamic>("USP_OrderConformation", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ValidateOrderConformation(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int Code, int OTP, int UserMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "Validate");
                parameters.Add("p_Code", Code);
                parameters.Add("p_OTP", OTP);
                parameters.Add("p_UserMaster_Code", UserMaster_Code);
                var result = await conn.QueryAsync<dynamic>("USP_SendOTPForDispatchValidation", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> ValidateOrderExcelFormat(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string ClientType)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_ClientType", ClientType);
                var result = await conn.QueryAsync<dynamic>("USP_ValidateOrderExcelFormat", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> GetPendingDataForInvoice(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string FromDate, string ToDate, int ClientMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "Locate");
                parameters.Add("p_Code", 0);
                parameters.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                parameters.Add("p_jsonData", "{}");
                parameters.Add("p_FromDate", FromDate);
                parameters.Add("p_ToDate", ToDate);
                parameters.Add("p_ClientMaster_Code", ClientMaster_Code);
                parameters.Add("p_IsInvoicedInDMS", "");
                parameters.Add("p_DispatchMaster_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_Invoicegenerate", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<dynamic> InvoiceMasterSaveData(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, tblInvoiceMasterSave model, int UserMaster_Code)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                var serializer = new JavaScriptSerializer();
                string jsonHeader = serializer.Serialize(model.JsonHeader ?? new Dictionary<string, object>());
                string jsonLines = serializer.Serialize(model.JsonLines ?? new List<Dictionary<string, object>>());

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("P_Code", model.Code);
                parameters.Add("p_jsonHeader", jsonHeader);
                parameters.Add("p_jsonLines", jsonLines);
                var creditCheck = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_ValidateInvoiceCreditLimit", parameters, commandType: CommandType.StoredProcedure);
                if (creditCheck != null && !Convert.ToString(creditCheck.Status ?? creditCheck.status).Equals("Y", StringComparison.OrdinalIgnoreCase))
                    return creditCheck;

                parameters.Add("P_Code", model.Code);
                parameters.Add("P_UserMaster_Code", UserMaster_Code);
                parameters.Add("p_jsonHeader", jsonHeader);
                parameters.Add("p_jsonLines", jsonLines);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>("USP_InvoiceMasterSaveData", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<VM_InvoiceGenerateData> GetInvoiceGenerateData(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int DispatchMaster_Code)
        {
            VM_InvoiceGenerateData vmInvoiceGenerateData = new VM_InvoiceGenerateData();
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_DispatchMaster_Code", DispatchMaster_Code);

                using var multi = await conn.QueryMultipleAsync(
                    "call USP_GetInvoiceGenerateData(@p_DispatchMaster_Code)",
                    parameters,
                    commandType: CommandType.Text);

                vmInvoiceGenerateData.InvoiceHeader = (await multi.ReadAsync<dynamic>()).ToList();
                vmInvoiceGenerateData.InvoiceLines = (await multi.ReadAsync<dynamic>()).ToList();
            }
            return vmInvoiceGenerateData;
        }
        public async Task<VM_DailyStockReport> GetDailyStockReport(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, string FromDate, string ToDate)
        {
            VM_DailyStockReport vmDailyStockReport = new VM_DailyStockReport();
            var parameters = new Dictionary<string, object>
            {
                { "@p_Mode", "" },
                { "@p_FromDate", FromDate },
                { "@p_ToDate", ToDate }
            };

            var dataTables = await Task.Run(() => CommonFunctions.DataTableArrayExecuteSqlQueryWithParameter(
                bizsolESMSConnectionDetails.DefultMysqlTemp,
                "call USP_ShowDashboardData(@p_Mode,@p_FromDate,@p_ToDate)",
                parameters,
                CommandType.Text
            ));

            vmDailyStockReport.DailyOrderReport = CommonFunctions.DatatableToDynamicList(dataTables[0]);
            vmDailyStockReport.LossOrderReport = CommonFunctions.DatatableToDynamicList(dataTables[1]);
            vmDailyStockReport.DeadStock = CommonFunctions.DatatableToDynamicList(dataTables[2]);
            vmDailyStockReport.MonthWiseSale = CommonFunctions.DatatableToDynamicList(dataTables[3]);
            vmDailyStockReport.AverageTrunAround = CommonFunctions.DatatableToDynamicList(dataTables[4]);
            vmDailyStockReport.TopCustomers = CommonFunctions.DatatableToDynamicList(dataTables[5]);
            vmDailyStockReport.Employee = CommonFunctions.DatatableToDynamicList(dataTables[6]);
            vmDailyStockReport.SaleLossOrder = CommonFunctions.DatatableToDynamicList(dataTables[7]);
            vmDailyStockReport.SaleReturn = CommonFunctions.DatatableToDynamicList(dataTables[8]);
            vmDailyStockReport.TatConfig = CommonFunctions.DatatableToDynamicList(dataTables[9]);
            vmDailyStockReport.TatMaster = CommonFunctions.DatatableToDynamicList(dataTables[10]);
            vmDailyStockReport.StockSummary = CommonFunctions.DatatableToDynamicList(dataTables[11]);
            vmDailyStockReport.Top10MinimumOrderParty = CommonFunctions.DatatableToDynamicList(dataTables[12]);
            vmDailyStockReport.Top10MaximumOrderParty = CommonFunctions.DatatableToDynamicList(dataTables[13]);
            vmDailyStockReport.ReorderLevelData = CommonFunctions.DatatableToDynamicList(dataTables[14]);
            vmDailyStockReport.UserWeeklyReport = CommonFunctions.DatatableToDynamicList(dataTables[15]);

            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters fastParams = new DynamicParameters();
                fastParams.Add("p_Mode", "LOCATE");
                fastParams.Add("p_FromDate", FromDate);
                fastParams.Add("p_ToDate", ToDate);
                fastParams.Add("p_Code", 0);
                fastParams.Add("p_IsMovingFast", "");
                fastParams.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                var fastMoving = await conn.QueryAsync<dynamic>("USP_FastMovingParts", fastParams, commandType: CommandType.StoredProcedure);
                vmDailyStockReport.FastMovingParts = fastMoving.ToList();

                DynamicParameters reorderParams = new DynamicParameters();
                reorderParams.Add("p_Mode", "REORDER_LOCATE");
                reorderParams.Add("p_FromDate", FromDate);
                reorderParams.Add("p_ToDate", ToDate);
                reorderParams.Add("p_Code", 0);
                reorderParams.Add("p_IsMovingFast", "");
                reorderParams.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                var fastReorder = await conn.QueryAsync<dynamic>("USP_FastMovingParts", reorderParams, commandType: CommandType.StoredProcedure);
                vmDailyStockReport.FastMovingReorderLevelData = fastReorder.ToList();
            }

            return vmDailyStockReport;
        }
        public async Task<IEnumerable<dynamic>> GetScanAndBillData(BizsolESMSConnectionDetails bizsolESMSConnectionDetails)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "Locate");
                parameters.Add("p_Code", 0);
                var result = await conn.QueryAsync<dynamic>("USP_ScanAndBillOrder", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<VM_OrderPickingPrint> GetOrderPickingPrint(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int OrderMaster_Code)
        {
            VM_OrderPickingPrint vmOrderPickingPrint = new VM_OrderPickingPrint();
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_OrderMaster_Code", OrderMaster_Code);

                using var multi = await conn.QueryMultipleAsync(
                    "call USP_GetOrderPickingPrint(@p_OrderMaster_Code)",
                    parameters,
                    commandType: CommandType.Text);

                vmOrderPickingPrint.OrderHeader = (await multi.ReadAsync<dynamic>()).ToList();
                vmOrderPickingPrint.OrderDetails = (await multi.ReadAsync<dynamic>()).ToList();
            }
            return vmOrderPickingPrint;
        }
        public async Task<IEnumerable<dynamic>> GetClientType(BizsolESMSConnectionDetails bizsolESMSConnectionDetails)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "CLIENTTYPE");
                parameters.Add("p_Code", 0);
                parameters.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                parameters.Add("p_jsonData", "{}");
                parameters.Add("p_jsonData1", "{}");
                parameters.Add("p_AccountName", "");
                parameters.Add("p_ItemName", "");
                var result = await conn.QueryAsync<dynamic>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<dynamic> UpdateIsInvoicedInDMS(BizsolESMSConnectionDetails bizsolESMSConnectionDetails, int p_DispatchMaster_Code, string p_IsInvoicedInDMS)
        {
            using (IDbConnection conn = new MySqlConnection(bizsolESMSConnectionDetails.DefultMysqlTemp))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_Mode", "INVOICEDINDMS");
                parameters.Add("p_Code", 0);
                parameters.Add("p_UserMaster_Code", bizsolESMSConnectionDetails.UserMaster_Code);
                parameters.Add("p_jsonData", "{}");
                parameters.Add("p_FromDate", "");
                parameters.Add("p_ToDate", "");
                parameters.Add("p_ClientMaster_Code", 0);
                parameters.Add("p_DispatchMaster_Code", p_DispatchMaster_Code);
                parameters.Add("p_IsInvoicedInDMS", p_IsInvoicedInDMS);
                var result = await conn.QueryAsync<dynamic>("USP_Invoicegenerate", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
      

    }
}
