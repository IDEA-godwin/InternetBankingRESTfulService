using Microsoft.AspNetCore.Mvc;

namespace InternetBankingRESTfulService.src.Api;

public interface IInternetBankingApi
{
   public ActionResult<ResponseDTO> GetApiVersion();

   public ActionResult<ResponseDTO> CalculateMD5(string data);

   public ActionResult<ResponseDTO> IsPasswordStrong(string password);
}
