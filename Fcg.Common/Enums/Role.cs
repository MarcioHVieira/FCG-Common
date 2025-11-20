using System.Text.Json.Serialization;

namespace Fcg.Common.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Role
    {
        Usuario,
        Administrador
    }
}
