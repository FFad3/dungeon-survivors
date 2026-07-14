namespace DungeonSurvivors.Engine.Windowing;

public interface IWindowFactory
{
    IWindow Create(WindowSettings settings);
}