using Fcg.Common.PdfGenerator.Documents;
using Fcg.Common.PdfGenerator.Models;
using QuestPDF.Fluent;

namespace Fcg.Common.PdfGenerator.Services
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        public byte[] GerarPdf<T>(T dados, DocumentoModelo modelo)
        {
            QuestPDF.Infrastructure.IDocument document = modelo switch
            {
                DocumentoModelo.CartaBoasVindas => new CertificadoDocument(dados as CertificadoModel),
                DocumentoModelo.NotaFiscalEletronica => new NotaFiscalDocument(dados as NotaFiscalEletronicaModel),
                _ => throw new NotSupportedException("Modelo de documento não suportado.")
            };

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}
