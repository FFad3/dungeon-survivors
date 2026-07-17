using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine.Games;

internal static class GameBootstrap
{
    public static GameDefinition Build(IGame game)
    {
        ArgumentNullException.ThrowIfNull(game);

        var builder = new GameBuilder();

        game.Configure(builder);

        return builder.Build();
    }
}