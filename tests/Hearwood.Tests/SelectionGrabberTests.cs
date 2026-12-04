namespace Hearwood.Tests;

public class SelectionGrabberTests
{
    // Regression: an app can leave empty text on the clipboard. Putting it back after the read hotkey's Ctrl+C
    // threw ArgumentNullException from Clipboard.SetText, which reached the WinForms exception dialog.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void TrySetText_skips_text_the_clipboard_cannot_hold(string? text)
    {
        Assert.Null(Record.Exception(() => SelectionGrabber.TrySetText(text)));
    }
}
