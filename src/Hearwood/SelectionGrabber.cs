namespace Hearwood;

/// <summary>
/// Gets the current selection in the foreground app: through UI Automation where the app supports it, which leaves the
/// clipboard alone, else (if <c>copyIfNeeded</c>) by sending Ctrl+C, which leaves the selection on the clipboard in
/// place of what was there. Must be called on the UI (STA) thread.
/// </summary>
public static class SelectionGrabber
{
    /// <param name="copyIfNeeded">
    /// Whether to fall back to Ctrl+C. Without it the clipboard is neither changed nor read, and null means UI
    /// Automation found no selected text.
    /// </param>
    public static async Task<string?> GrabAsync(bool copyIfNeeded)
    {
        var read = await UiaSelection.ReadFocusedAsync();
        if (!string.IsNullOrWhiteSpace(read)) return read;
        if (!copyIfNeeded) return null;

        // The hotkey's own modifiers (Ctrl+Alt) are still down; wait so our Ctrl+C isn't Ctrl+Alt+C.
        for (int i = 0; i < 30 && Native.AnyModifierDown(); i++) await Task.Delay(50);

        uint before = Native.GetClipboardSequenceNumber();
        Native.SendCtrlC();
        for (int i = 0; i < 15 && Native.GetClipboardSequenceNumber() == before; i++) await Task.Delay(40);

        // The copied selection, or, if nothing was selected and so nothing copied, whatever was on the clipboard.
        return TryGetText();
    }

    static string? TryGetText()
    {
        for (int i = 0; i < 5; i++)
        {
            try { return Clipboard.ContainsText() ? Clipboard.GetText() : null; }
            catch (System.Runtime.InteropServices.ExternalException) { Thread.Sleep(30); }
        }
        return null;
    }
}
