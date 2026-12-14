using System.Net.Mail;

namespace BibliotekaWebApp.Utils
{
    public class Helper
    {

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                string domain = email.Split('@').LastOrDefault()?.Split('.').LastOrDefault()!;
                return addr.Address == email && domain != null && domain.Length > 1;
            }
            catch
            {
                return false;
            }
        }
    }
}