namespace Fcg.Common.Email
{
    public interface IEmailService
    {
        Task EnviarEmail(string para, string assunto, string mensagem, byte[] anexoPdf = null, string nomeAnexo = "documento.pdf");
    }
}
