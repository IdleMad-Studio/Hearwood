namespace Hearwood.Tests;

public class UiaSelectionTests
{
    // Reads a real selection through UI Automation, which checks the COM interface declarations against Windows.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Reads_the_selection_without_the_clipboard(bool rich)
    {
        var read = await WithTextBox(rich, "Willow reads the selected words aloud.", 7, 18, UiaSelection.ReadWindowAsync);
        Assert.Equal("reads the selected", read);
    }

    [Fact]
    public async Task Gives_nothing_when_nothing_is_selected()
    {
        Assert.Null(await WithTextBox(false, "No selection here.", 3, 0, UiaSelection.ReadWindowAsync));
    }

    [Fact]
    public async Task Gives_nothing_for_an_element_without_text()
    {
        var read = await OnUiThread(() => new Button { Text = "Speak" }, b => UiaSelection.ReadWindowAsync(b.Handle));
        Assert.Null(read);
    }

    static Task<string?> WithTextBox(bool rich, string text, int start, int length, Func<IntPtr, Task<string?>> read) =>
        OnUiThread<TextBoxBase>(() =>
        {
            TextBoxBase box = rich ? new RichTextBox() : new TextBox();
            box.Text = text;
            box.HideSelection = false;
            return box;
        }, box =>
        {
            box.Select(start, length);
            return read(box.Handle);
        });

    /// <summary>
    /// Shows <paramref name="make"/>'s control in a form on its own STA thread with a message loop, which UI Automation
    /// needs to reach it, and runs <paramref name="act"/> there.
    /// </summary>
    static Task<string?> OnUiThread<T>(Func<T> make, Func<T, Task<string?>> act) where T : Control
    {
        var done = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            using var form = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new(-2000, -2000) };
            var control = make();
            form.Controls.Add(control);
            form.Shown += async (_, _) =>
            {
                try { done.SetResult(await act(control)); }
                catch (Exception e) { done.SetException(e); }
                form.Close();
            };
            Application.Run(form);
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return done.Task;
    }
}
