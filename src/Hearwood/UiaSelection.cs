using System.Runtime.InteropServices;

namespace Hearwood;

/// <summary>
/// Reads the selected text through UI Automation's text pattern, without touching the clipboard. Many apps support it
/// (browsers, Word, Notepad, WinForms, WPF and UWP apps); where it isn't supported this returns null and the caller
/// falls back to Ctrl+C.
/// </summary>
static class UiaSelection
{
    /// <summary>A hung app can block a UI Automation call; after this the caller stops waiting and copies instead.</summary>
    static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    /// <summary>The selection in the focused element, or null if it can't be read this way.</summary>
    public static Task<string?> ReadFocusedAsync() => ReadAsync(a => a.GetFocusedElement());

    /// <summary>The selection in a window's own element; used by the tests.</summary>
    public static Task<string?> ReadWindowAsync(IntPtr hwnd) => ReadAsync(a => a.ElementFromHandle(hwnd));

    /// <summary>
    /// UI Automation calls are made off the UI thread: the focused element may be one of Hearwood's own, and its
    /// provider answers on the UI thread.
    /// </summary>
    static async Task<string?> ReadAsync(Func<IUIAutomation, IUIAutomationElement?> element)
    {
        try { return await Task.Run(() => Read(element)).WaitAsync(Timeout); }
        catch (TimeoutException) { return null; }
    }

    static string? Read(Func<IUIAutomation, IUIAutomationElement?> element)
    {
        // Any failure means only that this way doesn't work for the app (access denied to an elevated app, an element
        // that went away, a provider error); the caller copies the selection instead.
        try
        {
            var automation = (IUIAutomation)new CUIAutomation8();
            if (element(automation)?.GetCurrentPattern(UIA_TextPatternId) is not IUIAutomationTextPattern pattern) return null;
            var ranges = pattern.GetSelection();
            if (ranges == null) return null;
            var parts = new List<string>();
            for (int i = 0; i < ranges.Length; i++)
                if (ranges.GetElement(i)?.GetText(-1) is { Length: > 0 } text) parts.Add(text);
            return parts.Count > 0 ? string.Join("\n", parts) : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    const int UIA_TextPatternId = 10014;

    // The interfaces below declare only the methods Hearwood calls. The methods before them in each vtable are
    // placeholders that keep the slots in order (UIAutomationClient.h); they are never called.

    [ComImport, Guid("e22ad333-b25f-460c-83d0-0581107395c9")]
    class CUIAutomation8;

    [ComImport, Guid("30cbe57d-d9d0-452a-ab13-7ac5ac4825ee"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IUIAutomation
    {
        void CompareElements();
        void CompareRuntimeIds();
        void GetRootElement();
        IUIAutomationElement? ElementFromHandle(IntPtr hwnd);
        void ElementFromPoint();
        IUIAutomationElement? GetFocusedElement();
    }

    [ComImport, Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IUIAutomationElement
    {
        void SetFocus();
        void GetRuntimeId();
        void FindFirst();
        void FindAll();
        void FindFirstBuildCache();
        void FindAllBuildCache();
        void BuildUpdatedCache();
        void GetCurrentPropertyValue();
        void GetCurrentPropertyValueEx();
        void GetCachedPropertyValue();
        void GetCachedPropertyValueEx();
        void GetCurrentPatternAs();
        void GetCachedPatternAs();
        [return: MarshalAs(UnmanagedType.IUnknown)]
        object? GetCurrentPattern(int patternId);
    }

    [ComImport, Guid("32eba289-3583-42c9-9c59-3b6d9a1e9b6a"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationTextPattern
    {
        void RangeFromPoint();
        void RangeFromChild();
        IUIAutomationTextRangeArray? GetSelection();
    }

    [ComImport, Guid("ce4ae76a-e717-4c98-81ea-47371d028eb6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationTextRangeArray
    {
        int Length { get; }
        IUIAutomationTextRange? GetElement(int index);
    }

    [ComImport, Guid("a543cc6a-f4ae-494b-8239-c814481187a8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationTextRange
    {
        void Clone();
        void Compare();
        void CompareEndpoints();
        void ExpandToEnclosingUnit();
        void FindAttribute();
        void FindText();
        void GetAttributeValue();
        void GetBoundingRectangles();
        void GetEnclosingElement();
        [return: MarshalAs(UnmanagedType.BStr)]
        string? GetText(int maxLength);
    }
}
