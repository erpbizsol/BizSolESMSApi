
using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IO.Compression;

namespace BizsolERP_API.Controllers.Common.Masters
{
    [Route("api/[Controller]")]
    [ApiController]
    public class DocumentAttachmentController : Controller
    {
        private readonly IDocumentMaster _DocumentMaster;
        public DocumentAttachmentController(IDocumentMaster DocumentMaster)
        {
            _DocumentMaster = DocumentMaster;
        }
        [HttpPost]
        [Route("DeleteAllAttachment")]
        public async Task<ActionResult<spOutputParameter>> DeleteAllAttachment(string MasterTableName, int MasterTableCode, string DetailTableName = "", int DetailTableCode = 0)
        {
            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DefultMysqlTemp!= null)
                {
                    var result = await _DocumentMaster.DeleteAllAttachment(_ERPConnectionDetails, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);
                    return Ok(result);
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetAllDocumentAttachment")]
        public async Task<IActionResult> GetAllDocument(string MasterTableName, int MasterTableCode, string DetailTableName = "", int DetailTableCode = 0)
        {

            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DefultMysqlTemp!= null)
                {
                    var result = await _DocumentMaster.GetAllDocument(_ERPConnectionDetails, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);
                    return Ok(result);
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        [Route("SaveDocumentMaster")]
        public async Task<IActionResult> SaveDocument([FromBody] IEnumerable<TY_DocumentMaster> DocumentMaster, int UserMaster_Code)
        {
            var CompanyCode = "gleng";
            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DocDBConStr!= null)
                {
                    var result = await _DocumentMaster.SaveDocument(_ERPConnectionDetails, DocumentMaster, UserMaster_Code);
                    return Ok(result);
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("DeleteDocumentMaster")]
        public async Task<ActionResult<spOutputParameter>> DeleteDocumentMaster(int Code, int UserMaster_Code, string ReasonForDelete)
        {
            var CompanyCode = "gleng";
            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DefultMysqlTemp!= null)
                {
                    var DocumentMaster = await _DocumentMaster.DeleteDocumentMaster(_ERPConnectionDetails, Code, UserMaster_Code, ReasonForDelete);
                    return Ok(DocumentMaster);
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet]
        [Route("ShowDocumentAttachment")]
        public async Task<IActionResult> ShowDocument(int DocumentMaster_Code, string IsDownload)
        {

            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DefultMysqlTemp!= null)
                {
                    var result = await _DocumentMaster.ShowDocument(_ERPConnectionDetails, DocumentMaster_Code);
                    if (result.Count > 0)
                    {
                        string sContentType = "Application/octet-stream";
                        string documentName = Convert.ToString(result[0]["DocumentName"]) ?? "";
                        byte[] documentContent = (byte[])result[0]["DocumentContent"];
                        switch (System.IO.Path.GetExtension(documentName).ToLower())

                        {

                            case ".txt":
                                sContentType = "text/plain";
                                break;
                            case ".pdf":
                                sContentType = "Application/pdf";

                                break;
                            case ".png":
                                sContentType = "image/png";

                                break;
                            case ".gif":
                                sContentType = "image/gif";

                                break;
                            case ".jpeg":

                            case ".jpg":
                                sContentType = "image/jpg";

                                break;
                            default:

                                sContentType = "Application/octet-stream";

                                break;

                        }
                        if (IsDownload.ToUpper() == "Y")
                        {
                            return File(documentContent, sContentType, documentName);
                        }
                        else
                        {
                            return File(documentContent, sContentType);
                        }
                    }
                    else
                    {
                        return StatusCode(500, "File not found!");
                    }
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("DownloadAllAttachment")]
        public async Task<IActionResult> DownloadAllAttachment(string MasterTableName, int MasterTableCode, string DetailTableName = "", int DetailTableCode = 0)
        {
            try
            {
                var _ERPConnectionDetails = CommonFunctions.InitializeERPConnection(HttpContext);
                if (_ERPConnectionDetails.DefultMysqlTemp!= null)
                {
                    var zipName = $"{MasterTableName}-AttachmentFiles-{DateTime.Now.ToString("yyyy_MM_dd-HH_mm_ss")}.zip";

                    using (MemoryStream ms = new MemoryStream())
                    {
                        //required: using System.IO.Compression;  
                        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                        {
                            //QUery the Products table and get all image content
                            //
                            var result = await _DocumentMaster.DownloadAllAttachment(_ERPConnectionDetails, MasterTableName, MasterTableCode, DetailTableName, DetailTableCode);

                            foreach (var file in result)
                            {
                                var entry = zip.CreateEntry((string)file["DocumentName"]);
                                using var fileStream = new MemoryStream((byte[])file["DocumentContent"]);
                                using var entryStream = entry.Open();
                                fileStream.CopyTo(entryStream);
                            }
                            ;
                        }
                        return File(ms.ToArray(), "application/zip", zipName);
                    }
                }
                else
                {
                    return StatusCode(500, "Error To Fetch Connection String");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }
    }
}
