
using Microsoft.AspNetCore.Mvc;

namespace InternetBankingRESTfulService.src.Api.Controllers
{
    [Route("bank/api")]
    [ApiController]
    public class InternetBankingApi(InternetBankingService bankingService) : ControllerBase, IInternetBankingApi
    {
        private readonly InternetBankingService bankingService = bankingService;

        [HttpGet("version")]
        [HttpGet("api-version")]
          public ActionResult<ResponseDTO> GetApiVersion()
        {
            var version = bankingService.GetApiVersion();
            return new ResponseDTO(200, "API version retrieved successfully.", new { Version = version });
        }

        [HttpGet("calc/MD5/{data}")]
        [HttpGet("calc/{data}/MD5")]
        public ActionResult<ResponseDTO> CalculateMD5(string data)
        {
            var hash = bankingService.CalculateMD5Hash(data);
            return new ResponseDTO(200, "MD5 hash calculated successfully.", new { Hash = hash });
        }

        [HttpGet("password/strong/{password}")]
        [HttpGet("is-password-strong/{password}")]
        public ActionResult<ResponseDTO> IsPasswordStrong([FromRoute] string password)
        {
            var isPasswordStrong = bankingService.IsPasswordStrong(password);
            return new ResponseDTO(200, "Password strength evaluated successfully.", new { IsPasswordStrong = isPasswordStrong });
        }
    }
}
