namespace Fcg.Common.Email
{
    public interface IModeloEmail
    {
        Task CodigoAtivacao(string email, string nome, string codigoAtivacao);
        Task SolicitacaoNovaSenha(string email, string nome, string codigoAtivacao);
        Task BoasVindas(string email, string nome, byte[] anexoPdf);
        Task NotaFiscal(string email, string nome, byte[] anexoPdf);
    }
}
