namespace Aster.Desktop.Models;

public sealed class AutomationPlan
{
    public string Message { get; set; } = "Plan ready for review.";
    public List<AutomationAction> Actions { get; set; } = [];
    public bool IsComplete { get; set; }
}

public sealed class AutomationAction
{
    public string Type { get; set; } = "";
    public int? X { get; set; }
    public int? Y { get; set; }
    public string? Text { get; set; }
    public string? Key { get; set; }
    public int? Milliseconds { get; set; }
    public string? ElementId { get; set; }

    public override string ToString() => Type.ToLowerInvariant() switch
    {
        "click" => $"Click at ({X}, {Y})",
        "type" => $"Paste text ({Text?.Length ?? 0} characters)",
        "press" => $"Press {Key}",
        "wait" => $"Wait {Milliseconds} ms",
        "invoke" => $"Activate accessible control {ElementId}",
        _ => $"Unsupported action: {Type}"
    };
}
