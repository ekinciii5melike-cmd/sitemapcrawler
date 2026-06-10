using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;


namespace sitemapcrawler.Services
{
    class MailService
    {
        private string _from = "yourmail@gmail.com";
        private string _password = "**** **** **** ****";
        private string _to = "yourmail@gmail.com";

        public void Send(string subject, string body)
        {
            try
            {
                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(_from, _password),
                    EnableSsl = true
                };

                var mail = new MailMessage(_from, _to, subject, body);

                smtp.Send(mail);

                Console.WriteLine("MAIL BAŞARIYLA GÖNDERİLDİ");
            }
            catch (Exception ex)
            {
                Console.WriteLine("MAIL HATASI: " + ex.Message);
            }
        }
    }
}
