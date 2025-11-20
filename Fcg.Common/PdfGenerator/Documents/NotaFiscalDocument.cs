using Fcg.Common.PdfGenerator.Models;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;

namespace Fcg.Common.PdfGenerator.Documents
{
    public class NotaFiscalDocument : IDocument
    {
        private readonly NotaFiscalEletronicaModel _dados;

        public NotaFiscalDocument(NotaFiscalEletronicaModel dados)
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
                        // Dados do emitente
                        col.Item().Text($"Emitente: {_dados.EmitenteRazaoSocial}").FontSize(14).Bold();
                        col.Item().Text($"CNPJ: {_dados.EmitenteCnpj}").FontSize(12);

                        col.Item().PaddingVertical(10).LineHorizontal(1);

                        // Dados da nota
                        col.Item().Text($"Nota Fiscal Nº: {_dados.Numero}").FontSize(13).Bold();
                        col.Item().Text($"Valor Total: {_dados.ValorTotal:C}").FontSize(12);

                        col.Item().PaddingVertical(10).LineHorizontal(1);

                        // Dados do cliente
                        col.Item().Text($"Cliente: {_dados.ClienteNome}").FontSize(12);
                    });
            });
        }
    }
}
