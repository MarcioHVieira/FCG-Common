using System.Net;
using System.Net.Mail;

namespace Fcg.Common.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(EmailSettings emailSettings)
        {
            _emailSettings = emailSettings;
        }

        public async Task EnviarEmail(string para, string assunto, string mensagem, byte[] anexoPdf = null, string nomeAnexo = "documento.pdf")
        {
            try
            {
                using (SmtpClient client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort))
                {
                    client.Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                    client.EnableSsl = true;

                    MailMessage mailMessage = new MailMessage
                    {
                        From = new MailAddress(_emailSettings.SmtpUser),
                        Subject = assunto,
                        Body = mensagem,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(para);

                    if (anexoPdf != null)
                    {
                        var stream = new MemoryStream(anexoPdf);
                        var attachment = new Attachment(stream, nomeAnexo, "application/pdf");
                        mailMessage.Attachments.Add(attachment);
                    }

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao enviar e-mail: {ex.Message}");
            }
        }
    }
}
