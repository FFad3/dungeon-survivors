using DungeonSurvivors.Engine.Contracts;

namespace DungeonSurvivors.Engine;

public sealed class Engine
{
    private readonly EngineTime _time = new();
    private readonly IWindow _window;
    private readonly IRenderer _renderer;

    private bool _isRunning;

    public Engine(IWindow window, IRenderer renderer)
    {
        _window = window;
        _renderer = renderer;
    }

    private void Initialize()
    {
        _window.Create(new WindowOptions());
        _renderer.Initialize();
    }


    public void Run()
    {
        if (_isRunning)
            throw new InvalidOperationException("Already game engine already running");

        _isRunning = true;

        try
        {
            Initialize();

            while (_isRunning)
            {
                _time.Update();

                if (_window.ShouldClose)
                {
                    Stop();
                    continue;
                }

                Update(_time.DeltaTime);
                _renderer.BeginFrame();
                Render();
                _renderer.EndFrame();
            }
        }
        finally
        {
            Shutdown();
            _isRunning = false;
        }
    }

    private void Render()
    {
        throw new NotImplementedException();
    }

    public void Stop()
    {
        _isRunning = false;
    }

    // Wykonywane w każdej iteracji głównej pętli.
    // Parametr deltaTime określa czas w sekundach od poprzedniej aktualizacji.
    private void Update(float deltaTime)
    {
    }

    // Wykonywane raz po zakończeniu głównej pętli.
    // Tutaj docelowo trafi sprzątanie zasobów silnika.
    private void Shutdown()
    {
        Console.WriteLine("Engine shutting down");
        _renderer.Shutdown();
        _window.Destroy();
    }
}