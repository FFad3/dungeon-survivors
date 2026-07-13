using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Scenes;

/// <summary>
/// Reprezentuje pojedynczą scenę aplikacji, na przykład menu,
/// poziom gry lub ekran ładowania.
/// </summary>
/// <remarks>
/// Scena jest zarządzana przez <see cref="SceneManager"/>.
/// Jej cykl życia przebiega w kolejności:
/// <see cref="Load"/>, wielokrotne wywołania
/// <see cref="Update"/> i <see cref="BuildFrame"/>,
/// a następnie <see cref="Unload"/>.
/// </remarks>
public interface IScene
{
    /// <summary>
    /// Inicjalizuje scenę i ładuje wymagane przez nią zasoby.
    /// </summary>
    /// <remarks>
    /// Metoda jest wywoływana jednokrotnie przed pierwszą aktualizacją sceny.
    /// Po jej wykonaniu scena powinna być gotowa do aktualizacji
    /// i budowania klatek renderowania.
    /// </remarks>
    void Load();

    /// <summary>
    /// Aktualizuje logikę sceny dla bieżącej klatki.
    /// </summary>
    /// <param name="context">
    /// Dane bieżącej aktualizacji, w tym czas klatki
    /// oraz stan urządzeń wejściowych.
    /// </param>
    void Update(in UpdateContext context);

    /// <summary>
    /// Dodaje do klatki polecenia renderujące wymagane przez scenę.
    /// </summary>
    /// <param name="frame">
    /// Klatka renderowania, do której scena dodaje polecenia.
    /// </param>
    /// <remarks>
    /// Metoda nie wykonuje bezpośredniego renderowania
    /// i nie powinna wywoływać renderera.
    /// </remarks>
    void BuildFrame(RenderFrame frame);

    /// <summary>
    /// Zwalnia zasoby należące do sceny.
    /// </summary>
    /// <remarks>
    /// Metoda jest wywoływana jednokrotnie przed usunięciem
    /// lub zastąpieniem sceny.
    /// Po jej wykonaniu scena nie będzie ponownie aktualizowana
    /// ani renderowana bez wcześniejszego wywołania
    /// <see cref="Load"/>.
    /// </remarks>
    void Unload();
}