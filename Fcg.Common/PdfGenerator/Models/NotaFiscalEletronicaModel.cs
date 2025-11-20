namespace Fcg.Common.PdfGenerator.Models
{
    public class NotaFiscalEletronicaModel
    {
        // Dados do emitente
        public string EmitenteRazaoSocial { get; set; } = "FIAP Cloud Games";
        public string EmitenteCnpj { get; set; } = "01.234.567/0001-89";

        // Dados da nota
        public string Numero { get; set; }
        public decimal ValorTotal { get; set; }

        // Dados do cliente
        public string ClienteNome { get; set; }
    }
}
