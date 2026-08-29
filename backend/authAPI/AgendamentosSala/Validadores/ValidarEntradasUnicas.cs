using System.Net.Mail;

namespace authAPI.AgendamentosSala.Validadores
{
    public static class ValidarEntradasUnicas
    {
        public static bool EmailValido(string email)
        {
            try
            {
                MailAddress mailAddress = new(email);
                return mailAddress.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
