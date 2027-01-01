namespace DEALER.Web.Services;

/// <summary>
/// Shared state for the Database Backup confirmation dialog.
///
/// The dialog must NOT be rendered inside the sidebar's `.nav-scrollable` container
/// (`overflow-y: auto` clips/scrolls a `position: fixed` overlay). It is rendered by
/// NavMenu right after that container — still within the same component tree, so the
/// button and the dialog share this circuit-scoped state.
/// </summary>
public class BackupModalState
{
    public bool IsOpen { get; private set; }
    public bool IsDownloading { get; private set; }
    public string ErrorMessage { get; private set; } = string.Empty;

    /// <summary>Raised whenever the dialog state changes, so the renderer can re-render.</summary>
    public event Action? OnChange;

    public void Open()
    {
        ErrorMessage = string.Empty;
        IsOpen = true;
        Notify();
    }

    public void Close()
    {
        if (IsDownloading)
        {
            // ডাউনলোড চলাকালে বন্ধ করা যাবে না
            return;
        }

        IsOpen = false;
        ErrorMessage = string.Empty;
        Notify();
    }

    public void BeginDownload()
    {
        IsDownloading = true;
        ErrorMessage = string.Empty;
        Notify();
    }

    public void EndDownload()
    {
        IsDownloading = false;
        Notify();
    }

    public void SetError(string message)
    {
        ErrorMessage = message;
        Notify();
    }

    public void CompleteDownload()
    {
        IsDownloading = false;
        IsOpen = false;
        ErrorMessage = string.Empty;
        Notify();
    }

    private void Notify() => OnChange?.Invoke();
}
