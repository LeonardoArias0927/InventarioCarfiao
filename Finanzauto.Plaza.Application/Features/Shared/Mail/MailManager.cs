using System.Net.Mail;
using System.Net;
using System.Text;

namespace Finanzauto.Plaza.Application.Features.Shared.Mail
{
    public static class MailManager
    {
        public static bool Send(Mail mail)
        {
            try
            {
                using (var message = new MailMessage())
                {
                    message.From = new MailAddress(mail.From, "Plaza", Encoding.UTF8);
                    for (int i = 0; i < mail.To.Length; i++)
                    {
                        message.To.Add(new MailAddress(mail.To[i]));
                    }
                    if (mail.CC != null)
                    {
                        for (int i = 0; i < mail.CC.Length; i++)
                        {
                            message.CC.Add(new MailAddress(mail.CC[i]));
                        }
                    }

                    if (mail.BCC != null)
                    {
                        for (int i = 0; i < mail.BCC.Length; i++)
                        {
                            message.Bcc.Add(new MailAddress(mail.BCC[i]));
                        }
                    }

                    message.Subject = mail.Subject;
                    message.Body = mail.Body;
                    message.BodyEncoding = Encoding.UTF8;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.IsBodyHtml = true;

                    using (var smtpClient = new SmtpClient())
                    {
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.EnableSsl = true;
                        smtpClient.Credentials = new NetworkCredential(mail.From, mail.Password);
                        smtpClient.Port = mail.Port;
                        smtpClient.Host = mail.Host;

                        smtpClient.Send(message);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }
    }
}
