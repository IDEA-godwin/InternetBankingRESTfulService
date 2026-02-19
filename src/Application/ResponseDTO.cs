namespace InternetBankingRESTfulService;

public class ResponseDTO(int statusCode, string message, object? data = null)
{
   public int StatusCode { get; set; } = statusCode;
   public string Message { get; set; } = message;
   public object? Data { get; set; } = data;
}
