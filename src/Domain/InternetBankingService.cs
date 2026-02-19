namespace InternetBankingRESTfulService;

using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

public class InternetBankingService
{

   public string GetApiVersion()
   {
      var now = DateTime.UtcNow;
      return $"{now.Year:D4}.{now.Month:D2}.{now.Day:D2}.1.0";
   }

   public string CalculateMD5Hash(string data)
   {
      using var md5 = MD5.Create();
      var inputBytes = Encoding.UTF8.GetBytes(data);
      var hashBytes = md5.ComputeHash(inputBytes);
      
      var sb = new StringBuilder();
      foreach (var b in hashBytes)
         sb.Append(b.ToString("X2"));
      
      return sb.ToString();
   }

   public bool IsPasswordStrong(string password)
   {
      Console.WriteLine($"Evaluating password strength for: {password}");
      if (password.Length < 8) 
         throw new WeakPasswordException("Password must be at least 8 characters long.");

      return password switch
      {
         var _ when Regex.IsMatch(password, @"\s") => 
            throw new WeakPasswordException("Password must not contain whitespace."),
         var _ when !Regex.IsMatch(password, @"[A-Z]") => 
            throw new WeakPasswordException("Password must contain at least one uppercase letter."),
         var _ when !Regex.IsMatch(password, @"[a-z]") =>
            throw new WeakPasswordException("Password must contain at least one lowercase letter."),
         var _ when !Regex.IsMatch(password, @"[0-9]") =>
            throw new WeakPasswordException("Password must contain at least one digit."),
         var _ when !Regex.IsMatch(password, @"[^A-Za-z0-9]") =>
            throw new WeakPasswordException("Password must contain at least one special character."),
         _ => true
      };
   }
}
