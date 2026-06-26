namespace TimeCapsule.Services;

/// <summary>
/// Проста навігація на основі подій.
/// ShellViewModel підписується та виставляє CurrentPage.
/// </summary>
public class NavigationService
{
    public event Action<object>? Navigated;

    public void NavigateTo(object pageViewModel) => Navigated?.Invoke(pageViewModel);
}
