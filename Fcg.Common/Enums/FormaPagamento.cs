using System.Text.Json.Serialization;

namespace Fcg.Common.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FormaPagamento
    {
        Boleto,
        Cartao,
        Pix,
    }
}
