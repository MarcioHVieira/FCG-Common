namespace Fcg.Common.PdfGenerator.Services
{
    public interface IPdfGeneratorService
    {
        byte[] GerarPdf<T>(T dados, DocumentoModelo modelo);
    }

    public enum DocumentoModelo
    {
        CartaBoasVindas,
        NotaFiscalEletronica
    }
}
