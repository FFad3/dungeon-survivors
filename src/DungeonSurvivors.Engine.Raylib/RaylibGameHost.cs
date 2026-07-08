using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Raylib;

public sealed class RaylibGameHost
{
    private readonly RenderFrame _frame = new();
    private readonly RaylibGameHostOptions _options = new();
    private readonly IRenderer _renderer;

    public RaylibGameHost(Action<RaylibGameHostOptions>? configure = null)
    {
        configure?.Invoke(_options);
        _renderer = new RaylibRenderer(_options.RenderOptions);
    }

    private void Initialize()
    {
        Raylib_cs.Raylib.InitWindow(
            _options.Width,
            _options.Height,
            _options.Title
        );

        Raylib_cs.Raylib.SetTargetFPS(_options.TargetFps);
    }

    public void Run(IGame game)
    {
        ArgumentNullException.ThrowIfNull(game);

        Initialize();

        try
        {
            game.Load();

            while (!Raylib_cs.Raylib.WindowShouldClose())
            {
                float deltaTime = Raylib_cs.Raylib.GetFrameTime();

                game.Update(deltaTime);
                _frame.Clear();
                game.BuildRenderFrame(_frame);
                _frame.FinalizeForRendering();
                _renderer.Render(_frame);
            }

            game.Unload();
        }
        finally
        {
            Raylib_cs.Raylib.CloseWindow();
        }
    }
}