using Aster.Desktop.Models;

namespace Aster.Desktop.Services;

public static class SafetyPolicy
{
    private static readonly HashSet<string> AllowedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "TAB","ENTER","ESC","ESCAPE","BACKSPACE","DELETE","SPACE","UP","DOWN","LEFT","RIGHT",
        "HOME","END","PAGEUP","PAGEDOWN","CTRL+A","CTRL+C","CTRL+V","CTRL+X","CTRL+Z",
        "CTRL+S","CTRL+F","CTRL+L","ALT+TAB","SHIFT+TAB"
    };

    private static readonly string[] SensitiveTerms =
    {
        "password","passcode","one-time code","otp","verification code","credit card","cvv",
        "bank account","payment","purchase","delete permanently","send message","send email",
        "submit order","transfer money","change password","security settings"
    };

    public static void Validate(AutomationPlan plan, int width, int height)
    {
        if (plan is null || plan.Actions is null)
            throw new InvalidOperationException("The model returned an incomplete action plan.");
        if (plan.Actions.Count > 20) throw new InvalidOperationException("Plans are limited to 20 actions.");
        if (plan.IsComplete && plan.Actions.Count > 0)
            throw new InvalidOperationException("A completed task cannot contain further actions.");
        if (plan.Message is null || plan.Message.Length > 1200)
            throw new InvalidOperationException("The plan message is missing or exceeds 1200 characters.");

        foreach (var action in plan.Actions)
            ValidateAction(action, width, height);
    }

    /// <summary>Revalidates one action immediately before it is dispatched.</summary>
    public static void ValidateAction(AutomationAction? action, int width, int height)
    {
        if (action is null || string.IsNullOrWhiteSpace(action.Type))
            throw new InvalidOperationException("The plan contains an empty action.");
        if (width <= 0 || height <= 0)
            throw new InvalidOperationException("The current display dimensions are unavailable.");

        switch (action.Type!.ToLowerInvariant())
        {
            case "click":
                if (action.Text is not null || action.Key is not null || action.Milliseconds is not null || action.ElementId is not null)
                    throw new InvalidOperationException("Click actions may contain only coordinates.");
                if (action.X is null || action.Y is null || action.X < 0 || action.Y < 0 ||
                    action.X >= width || action.Y >= height)
                    throw new InvalidOperationException("Click coordinate is outside the current screen.");
                break;
            case "type":
                if (action.X is not null || action.Y is not null || action.Key is not null || action.Milliseconds is not null || action.ElementId is not null)
                    throw new InvalidOperationException("Type actions may contain only text.");
                if (string.IsNullOrWhiteSpace(action.Text) || action.Text!.Length > 1000)
                    throw new InvalidOperationException("Text must contain 1–1000 characters.");
                if (ContainsSensitiveIntent(action.Text!))
                    throw new InvalidOperationException("Sensitive or high-impact text must be entered manually.");
                break;
            case "press":
                if (action.X is not null || action.Y is not null || action.Text is not null || action.Milliseconds is not null || action.ElementId is not null)
                    throw new InvalidOperationException("Press actions may contain only an approved key.");
                if (string.IsNullOrWhiteSpace(action.Key) || !AllowedKeys.Contains(action.Key!))
                    throw new InvalidOperationException($"Keyboard shortcut '{action.Key}' is not allowed.");
                break;
            case "wait":
                if (action.X is not null || action.Y is not null || action.Text is not null || action.Key is not null || action.ElementId is not null)
                    throw new InvalidOperationException("Wait actions may contain only a duration.");
                if (action.Milliseconds is null || action.Milliseconds < 0 || action.Milliseconds > 5000)
                    throw new InvalidOperationException("Wait must be between 0 and 5000 ms.");
                break;
            case "invoke":
                if (action.X is not null || action.Y is not null || action.Text is not null ||
                    action.Key is not null || action.Milliseconds is not null)
                    throw new InvalidOperationException("Invoke actions may contain only an accessible element ID.");
                if (!IsValidElementId(action.ElementId))
                    throw new InvalidOperationException("Invoke action must reference a current accessible element ID.");
                break;
            default:
                throw new InvalidOperationException($"Action '{action.Type}' is not supported.");
        }
    }

    private static bool IsValidElementId(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var identifier = value!;
        if (identifier.Length < 2 || identifier.Length > 3 || identifier[0] != 'e') return false;
        return int.TryParse(identifier.Substring(1), out var index) && index >= 1 && index <= 60;
    }

    public static bool ContainsSensitiveIntent(string text) =>
        SensitiveTerms.Any(term => text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
}
