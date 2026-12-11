using WpfVisualTreeMcp.Shared.Models;
using WpfVisualTreeMcp.Shared.Ipc;

namespace WpfVisualTreeMcp.Automation.Infrastructure;

/// <summary>
/// Bridge for inter-process communication with the injected inspector DLL.
/// </summary>
public interface IIpcBridge
{
    Task<ControlOperationResponse> ControlOperationAsync(ControlOperationRequest request);
    Task<WindowResponse> WindowAsync(WindowRequest request);
    Task<PropertySubscription> ObservePropertyAsync(string elementHandle, string propertyName);
    Task UnwatchPropertyAsync(string watchId);
    Task<RecordingState> RecordAsync(string action, string? name = null, bool showOutline = false);
    Task<ReplayResult> ReplayAsync(RecordedWorkflow workflow, int timeoutMs = 120000);
    Task<string?> AssertElementAsync(string elementHandle, string propertyName, string expectedValue);
    Task<DiagnosticReport> ReportAsync(string? rootHandle, int maxElements, int maxDepth, int maxFindings);

    /// <summary>
    /// Gets the visual tree from the attached process.
    /// </summary>
    Task<VisualTreeResult> GetVisualTreeAsync(string? rootHandle, int maxDepth);

    /// <summary>
    /// Gets properties of an element.
    /// </summary>
    Task<ElementPropertiesResult> GetElementPropertiesAsync(string elementHandle);

    /// <summary>
    /// Finds elements matching the specified criteria (type, name, visible text, property values, visibility).
    /// </summary>
    Task<FindElementsResult> FindElementsAsync(string? rootHandle, string? typeName, string? elementName,
        string? text, Dictionary<string, string>? propertyFilter, bool visibleOnly = false, int maxResults = 50, string? automationId = null);

    /// <summary>
    /// Finds ALL elements matching the specified criteria without limit (deep search).
    /// WARNING: This can return a large number of results. Use with caution.
    /// </summary>
    Task<FindElementsResult> FindElementsDeepAsync(string? rootHandle, string? typeName, string? elementName,
        string? text = null, Dictionary<string, string>? propertyFilter = null, bool visibleOnly = false, string? automationId = null);

    /// <summary>
    /// Gets bindings for an element.
    /// </summary>
    Task<BindingsResult> GetBindingsAsync(string elementHandle);

    /// <summary>
    /// Gets all binding errors in the application.
    /// </summary>
    Task<BindingErrorsResult> GetBindingErrorsAsync();

    /// <summary>
    /// Gets resources at the specified scope.
    /// </summary>
    Task<ResourcesResult> GetResourcesAsync(string scope, string? elementHandle);

    /// <summary>
    /// Gets styles for an element.
    /// </summary>
    Task<StylesResult> GetStylesAsync(string elementHandle);

    /// <summary>
    /// Starts watching a property for changes.
    /// </summary>
    Task<string> WatchPropertyAsync(string elementHandle, string propertyName);

    /// <summary>
    /// Highlights an element in the target application.
    /// </summary>
    Task HighlightElementAsync(string elementHandle, int durationMs);

    /// <summary>
    /// Gets layout information for an element.
    /// </summary>
    Task<LayoutInfoResult> GetLayoutInfoAsync(string elementHandle);

    /// <summary>
    /// Explains why a property has its current value: value source and, for bindings, the
    /// hop-by-hop resolution of the path against the source (where it breaks).
    /// </summary>
    Task<EvaluateBindingResult> EvaluateBindingAsync(string elementHandle, string propertyName);

    /// <summary>
    /// Explains an element's Style and ControlTemplate triggers, each evaluated against the
    /// current state (condition, current value, active, setters). When <paramref name="propertyName"/>
    /// is given, also attributes that property's value to the style setter or active trigger that set it.
    /// </summary>
    Task<ExplainTriggersResult> ExplainTriggersAsync(string elementHandle, string? propertyName);

    /// <summary>
    /// Captures a snapshot of an element subtree (or the main window), stored under a label
    /// for a later diff.
    /// </summary>
    Task<SnapshotResult> SnapshotAsync(string? elementHandle, string? label, int maxDepth);

    /// <summary>
    /// Diffs two previously captured snapshots, returning changed/added/removed elements.
    /// </summary>
    Task<DiffResult> DiffAsync(string before, string after);

    /// <summary>
    /// Live-edits a dependency property on an element (converting the string value to the
    /// property's type), recording an undo entry. STATE-CHANGING.
    /// </summary>
    Task<SetPropertyResult> SetPropertyAsync(string elementHandle, string propertyName, string value);

    /// <summary>
    /// Reverts live property edits: the most recent match (optionally filtered by handle
    /// and/or property) or, when <paramref name="all"/> is true, every pending edit.
    /// </summary>
    Task<RevertPropertyResult> RevertPropertyAsync(bool all, string? elementHandle, string? propertyName);

    /// <summary>
    /// Polls until an element matching the criteria satisfies the condition
    /// ("visible", "exists", "enabled", or "hidden") or the timeout elapses.
    /// </summary>
    Task<WaitForResult> WaitForElementAsync(string? rootHandle, string? typeName, string? elementName,
        string? text, string condition, int timeoutMs, int pollIntervalMs, string? automationId = null);

    /// <summary>
    /// Exports the visual tree in the specified format.
    /// </summary>
    Task<ExportResult> ExportTreeAsync(string? elementHandle, string format);

    /// <summary>
    /// Captures a screenshot of the target window or element.
    /// <paramref name="mode"/> "render" (default) re-renders the visual off-screen;
    /// "screen" captures the on-screen pixels via GDI, including open Popups,
    /// ComboBox dropdowns, context menus and tooltips.
    /// <paramref name="fullContent"/> captures all content in a ScrollViewer and
    /// is supported by render mode only.
    /// </summary>
    Task<ScreenshotResult> CaptureScreenshotAsync(string? elementHandle, int maxWidth, int maxHeight, string mode = "auto", bool fullContent = false);

    /// <summary>
    /// Gets the DataContext chain for an element.
    /// </summary>
    Task<DataContextResult> GetDataContextAsync(string elementHandle);

    /// <summary>
    /// Clears all captured binding errors.
    /// </summary>
    Task ClearBindingErrorsAsync();

    /// <summary>
    /// Clicks an element. Uses UI Automation by default; when <paramref name="physical"/>
    /// is true, performs a real OS mouse click at the element's screen position.
    /// <paramref name="clickType"/>: "single" (default), "double" or "right" —
    /// double/right always use the physical path.
    /// </summary>
    Task<ClickResult> ClickElementAsync(string elementHandle, bool physical, string? clickType = null, double? x = null, double? y = null);

    /// <summary>Accepts exactly one handle or exact AutomationId; ID resolution requires a unique match.</summary>
    Task<string> ResolveElementHandleAsync(string? elementHandle, string? automationId, string? rootHandle = null);

    /// <summary>Read-only unique ID lookup; only a missing element returns null. Ambiguity and transport errors throw.</summary>
    Task<string?> TryResolveAutomationIdAsync(string automationId, string? rootHandle = null);

    Task<MousePointerResult> MousePointerAsync(MousePointerOptions options);

    /// <summary>Sends a complete physical mouse drag while keeping the target UI responsive.</summary>
    Task<DragResult> DragAsync(DragOptions options);

    /// <summary>Injects one- or two-contact touch input with native Windows APIs.</summary>
    Task<TouchGestureResult> TouchGestureAsync(TouchGestureOptions options);

    /// <summary>
    /// Selects an item in a Selector control (ComboBox, ListBox, ListView, TabControl)
    /// by visible text or zero-based index. Works with virtualized items.
    /// </summary>
    Task<SelectItemResult> SelectItemAsync(string elementHandle, string? itemText, int? index);

    /// <summary>
    /// Sets the text/value of an element. Uses UI Automation IValueProvider by default,
    /// with TextBox/PasswordBox/reflected fallbacks. When <paramref name="physical"/>
    /// is true, focuses the element and types via OS keyboard input.
    /// </summary>
    Task<SetTextResult> SetTextAsync(string elementHandle, string text, bool physical);

    /// <summary>
    /// Sends a keyboard shortcut or key combination (e.g. "Ctrl+S", "Enter", "F5") to
    /// the given element via OS keyboard input. When <paramref name="elementHandle"/>
    /// is null, the keys go to whatever currently has keyboard focus.
    /// </summary>
    Task<SendKeysResult> SendKeysAsync(string? elementHandle, string keys);
}
