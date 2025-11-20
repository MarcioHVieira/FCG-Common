using Fcg.Common.PdfGenerator.Models;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;

namespace Fcg.Common.PdfGenerator.Documents
{
    public class CertificadoDocument : IDocument
    {
        private readonly CertificadoModel _dados;

        public CertificadoDocument(CertificadoModel dados)
        {
            _dados = dados;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(50);
                page.Content()
                    .Column(col =>
                    {
                        col.Item().Text($"Certifico que {_dados.NomeUsuario} é membro da família FIAP Cloud Games").FontSize(20).Bold();
                        col.Item().Text($"Seu cadastro foi realizado em {_dados.DataCadastro:dd/MM/yyyy}.");
                    });
            });
        }
    }
}
