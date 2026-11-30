using Bizsol_ESMS_API.Interface;
using Bizsol_ESMS_API.Model;
using Microsoft.AspNetCore.Mvc;

namespace Bizsol_ESMS_API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class GatePassController : ControllerBase
    {
        private readonly IGatePass _gatePass;

        public GatePassController(IGatePass gatePass)
        {
            _gatePass = gatePass;
        }

        [HttpGet]
        [Route("ShowGatePass")]
        public async Task<IActionResult> ShowGatePass()
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.ShowGatePass(connection));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("ShowGatePassByCode")]
        public async Task<ActionResult<VM_GatePassList>> ShowGatePassByCode(int Code)
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.ShowGatePassByCode(connection, Code));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("SaveGatePass")]
        public async Task<IActionResult> SaveGatePass([FromBody] VM_GatePass model)
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.SaveGatePass(connection, model));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("DeleteGatePass")]
        public async Task<IActionResult> DeleteGatePass(int Code)
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.DeleteGatePass(connection, Code));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("VerifyGatePass")]
        public async Task<IActionResult> VerifyGatePass(int Code)
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.VerifyGatePass(connection, Code));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetReturnTypeDropDown")]
        public async Task<IActionResult> GetReturnTypeDropDown()
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.GetReturnTypeDropDown(connection));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetNatureDropDown")]
        public async Task<IActionResult> GetNatureDropDown()
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.GetNatureDropDown(connection));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetNonStockItems")]
        public async Task<IActionResult> GetNonStockItems()
        {
            try
            {
                var connection = CommonFunctions.InitializeERPConnection(HttpContext);
                if (connection.DefultMysqlTemp != null)
                    return Ok(await _gatePass.GetNonStockItems(connection));
                return StatusCode(500, "Error To Fetch Connection String");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}