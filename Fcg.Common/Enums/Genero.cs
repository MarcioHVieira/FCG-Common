using System.Text.Json.Serialization;

namespace Fcg.Common.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Genero
    {
        Acao = 1,
        Aventura,
        RPG,
        FPS,
        TPS,
        Plataforma,
        Luta,
        Corrida,
        Esportes,
        Estrategia,
        SurvivalHorror,
        BattleRoyale,
        Simulacao,
        Roguelike,
        MMORPG,
        Metroidvania,
        Puzzle,
        Idle,
        DeckBuilding,
        Sandbox
    }
}
