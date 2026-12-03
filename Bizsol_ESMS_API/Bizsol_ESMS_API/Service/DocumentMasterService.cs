using System.Data;
using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace Bizsol_ESMS_API.Service
{
    public class DocumentMasterService : IDocumentMaster
    {
        private const string ProcName = "dbo.USP_WebAPI_AllAttachment";
        private const string TableTypeName = "dbo.TY_DocumentMaster";

        public async Task<IEnumerable<dynamic>> GetAllDocument(BizsolESMSConnectionDetails details, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode)
        {
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "GETALLATTCHDOCUMENT", 0, details.UserMaster_Code, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);
            var rows = await conn.QueryAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
            return rows.Select(r =>
            {
                var d = (IDictionary<string, object>)r;
                return (dynamic)new
                {
                    Code = d["Code"],
                    DocumentParticulars = d["DocumentParticulars"],
                    DocumentName = d["DocumentName"]
                };
            }).ToList();
        }

        public async Task<spOutputParameter> SaveDocument(BizsolESMSConnectionDetails details, IEnumerable<TY_DocumentMaster> DocumentMaster, int UserMaster_Code)
        {
            var docs = (DocumentMaster ?? Array.Empty<TY_DocumentMaster>()).ToList();
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "SAVEDATA", docs.FirstOrDefault()?.Code ?? 0, UserMaster_Code, documents: docs);
            await conn.ExecuteAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
            return ReadOutput(parameters);
        }

        public async Task<spOutputParameter> DeleteAllAttachment(BizsolESMSConnectionDetails details, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode)
        {
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "DELETE_ALL_ATTACHMENT", 0, details.UserMaster_Code, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);
            await conn.ExecuteAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
            return ReadOutput(parameters);
        }

        public async Task<spOutputParameter> DeleteDocumentMaster(BizsolESMSConnectionDetails details, int Code, int UserMaster_Code, string ReasonForDelete)
        {
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "DELETE", Code, UserMaster_Code, reasonForDelete: ReasonForDelete);
            await conn.ExecuteAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
            return ReadOutput(parameters);
        }

        public async Task<List<Dictionary<string, object>>> ShowDocument(BizsolESMSConnectionDetails details, int DocumentMaster_Code)
        {
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "SHOWATTCHDOCUMENT", DocumentMaster_Code, details.UserMaster_Code);
            var rows = await conn.QueryAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
            return ToDictionaryList(rows);
        }

        public async Task<List<Dictionary<string, object>>> DownloadAllAttachment(BizsolESMSConnectionDetails details, string MasterTableName, int MasterTableCode, string DetailTableName, int DetailTableCode)
        {
            using var conn = await OpenSql(details);
            var parameters = await BuildParameters(conn, "DOWNLOADALLATTACHMENT", 0, details.UserMaster_Code, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);
            var rows = await conn.QueryAsync(ProcName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
            return ToDictionaryList(rows);
        }

        private static async Task<SqlConnection> OpenSql(BizsolESMSConnectionDetails details)
        {
            dynamic? cfg;
            using (IDbConnection conn = new MySqlConnection(details.DefultMysqlTemp))
            {
                var p = new DynamicParameters();
                p.Add("Operation", "SQLCONFIG");
                p.Add("p_Template", null);
                p.Add("p_FromDate", null);
                p.Add("p_ToDate", null);
                p.Add("p_UserMaster_Code", details.UserMaster_Code);
                p.Add("O_Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                p.Add("O_Status", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                cfg = (await conn.QueryAsync<dynamic>("USP_AllAttachment", p, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }

            if (cfg == null)
                throw new InvalidOperationException("Active SQL Server configuration not found (F_TallyDBConfigrution).");

            var c = (IDictionary<string, object>)cfg;
            string Val(string k) => c.TryGetValue(k, out var v) && v != null ? Convert.ToString(v)!.Trim() : "";

            string server = Val("sqladdress");
            if (server == "") server = Val("VpnSqlIpAddress");
            string port = Val("MySqlPort");
            if (server == "")
                throw new InvalidOperationException("SQL Server address is empty in F_TallyDBConfigrution.");

            var csb = new SqlConnectionStringBuilder
            {
                DataSource = port != "" ? $"{server},{port}" : server,
                InitialCatalog = Val("LoginDatabase"),
                UserID = Val("userid"),
                Password = Val("pwd"),
                TrustServerCertificate = true,
                Encrypt = false,
                ConnectTimeout = 15
            };

            var sql = new SqlConnection(csb.ConnectionString);
            await sql.OpenAsync();
            return sql;
        }

        private static async Task<DynamicParameters> BuildParameters(SqlConnection conn, string mode, int code, int userCode,
            string masterTableName = "", int masterTableCode = 0,
            string detailTableName = "", int detailTableCode = 0,
            string reasonForDelete = "", IReadOnlyList<TY_DocumentMaster>? documents = null)
        {
            var table = await CreateDocumentTable(conn);
            foreach (var doc in documents ?? Array.Empty<TY_DocumentMaster>())
                AddDocumentRow(table, doc);

            var p = new DynamicParameters();
            p.Add("@Mode", mode);
            p.Add("@Code", code);
            p.Add("@UserMaster_Code", userCode);
            p.Add("@ReasonForDelete", reasonForDelete ?? "");
            p.Add("@MasterTableName", masterTableName ?? "");
            p.Add("@MasterTableCode", masterTableCode);
            p.Add("@DetailTableName", detailTableName ?? "");
            p.Add("@DetailTableCode", detailTableCode);
            p.Add("@DocumentMaster", table.AsTableValuedParameter(TableTypeName));
            p.Add("@Status", dbType: DbType.StringFixedLength, direction: ParameterDirection.Output, size: 1);
            p.Add("@Msg", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
            return p;
        }

        private static async Task<DataTable> CreateDocumentTable(SqlConnection conn)
        {
            const string sql = @"
            SELECT c.name, t.name AS TypeName
            FROM sys.table_types tt
            INNER JOIN sys.columns c ON c.object_id = tt.type_table_object_id
            INNER JOIN sys.types t ON t.user_type_id = c.user_type_id
            WHERE tt.name = 'TY_DocumentMaster' AND tt.schema_id = SCHEMA_ID('dbo')
            ORDER BY c.column_id";

            var table = new DataTable();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                table.Columns.Add(reader.GetString(0), ClrType(reader.GetString(1)));

            if (table.Columns.Count == 0)
                throw new InvalidOperationException("dbo.TY_DocumentMaster was not found in database " + conn.Database + ".");
            return table;
        }

        private static void AddDocumentRow(DataTable table, TY_DocumentMaster doc)
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["Code"] = doc.Code,
                ["DocumentParticulars"] = doc.DocumentParticulars ?? "",
                ["DocumentName"] = doc.DocumentName ?? "",
                ["DocumentRevision"] = doc.DocumentRevision ?? "",
                ["DocumentID"] = doc.DocumentID ?? "",
                ["Remarks"] = doc.Remarks ?? "",
                ["MasterTableName"] = doc.MasterTableName ?? "",
                ["MasterTableCode"] = doc.MasterTableCode,
                ["DetailTableName"] = doc.DetailTableName ?? "",
                ["DetailTableCode"] = doc.DetailTableCode,
                ["LinkedWith"] = string.IsNullOrEmpty(doc.LinkedWith) ? "N" : doc.LinkedWith,
                ["DocumentContent"] = doc.DocumentContent ?? Array.Empty<byte>(),
                ["EntryNo"] = doc.EntryNo ?? "",
                ["EntryDate"] = doc.EntryDate ?? DateTime.Now,
                ["F_DefaultAttachmentOption_Code"] = doc.F_DefaultAttachmentOption_Code
            };

            var row = table.NewRow();
            foreach (DataColumn col in table.Columns)
            {
                values.TryGetValue(col.ColumnName, out var value);
                row[col] = Coerce(value, col.DataType);
            }
            table.Rows.Add(row);
        }

        private static object Coerce(object? value, Type target)
        {
            if (target == typeof(string))
            {
                if (value is DateTime date) return date.ToString("yyyy-MM-dd HH:mm:ss");
                return value == null ? "" : Convert.ToString(value) ?? "";
            }
            if (target == typeof(byte[]))
                return value as byte[] ?? Array.Empty<byte>();
            if (target == typeof(DateTime))
            {
                if (value is DateTime date) return date;
                return DateTime.TryParse(Convert.ToString(value), out var parsed) ? parsed : DateTime.Now;
            }
            if (target == typeof(int) || target == typeof(long) || target == typeof(short) || target == typeof(byte) || target == typeof(decimal))
            {
                var text = value == null ? "" : Convert.ToString(value)?.Trim() ?? "";
                if (text.Length == 0) text = "0";
                return Convert.ChangeType(text, target, System.Globalization.CultureInfo.InvariantCulture);
            }
            if (value != null && target.IsInstanceOfType(value)) return value;
            return Activator.CreateInstance(target)!;
        }

        private static Type ClrType(string sqlType) => sqlType.ToLowerInvariant() switch
        {
            "int" => typeof(int),
            "bigint" => typeof(long),
            "smallint" => typeof(short),
            "tinyint" => typeof(byte),
            "bit" => typeof(bool),
            "decimal" or "numeric" or "money" => typeof(decimal),
            "datetime" or "datetime2" or "smalldatetime" or "date" => typeof(DateTime),
            "varbinary" or "binary" or "image" => typeof(byte[]),
            _ => typeof(string)
        };

        private static spOutputParameter ReadOutput(DynamicParameters parameters)
        {
            var output = new spOutputParameter { Status = "N", Msg = "" };
            try { output.Status = (parameters.Get<string>("@Status") ?? "N").Trim(); } catch { }
            try { output.Msg = parameters.Get<string>("@Msg") ?? ""; } catch { }
            return output;
        }

        private static List<Dictionary<string, object>> ToDictionaryList(IEnumerable<dynamic> rows)
        {
            return rows.Cast<IDictionary<string, object>>()
                       .Select(r => new Dictionary<string, object>(r))
                       .ToList();
        }
    }
}