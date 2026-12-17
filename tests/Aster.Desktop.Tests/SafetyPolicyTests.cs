using Aster.Desktop.Models;
using Aster.Desktop.Services;
using Xunit;

namespace Aster.Desktop.Tests;

public sealed class SafetyPolicyTests
{
    [Fact]
    public void AcceptsClickInsideScreen()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "click", X = 10, Y = 20 }] };
        SafetyPolicy.Validate(plan, 1920, 1080);
    }

    [Fact]
    public void RejectsClickOutsideScreen()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "click", X = 1920, Y = 20 }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsSensitiveText()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "type", Text = "enter password" }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsUnknownAction()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "run_shell" }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsMoreThanTwentyActions()
    {
        var plan = new AutomationPlan { Actions = Enumerable.Range(0, 21)
            .Select(_ => new AutomationAction { Type = "wait", Milliseconds = 1 }).ToList() };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsUnexpectedFieldsOnClickAction()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "click", X = 10, Y = 20, Text = "unexpected" }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsOversizedPlanMessage()
    {
        var plan = new AutomationPlan { Message = new string('x', 1201), Actions = [] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsUnapprovedShortcut()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "press", Key = "WIN+R" }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }
    [Fact]
    public void AcceptsApprovedKeyboardShortcutCaseInsensitively()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "press", Key = "ctrl+l" }] };
        SafetyPolicy.Validate(plan, 1920, 1080);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5001)]
    public void RejectsWaitOutsideAllowedRange(int milliseconds)
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "wait", Milliseconds = milliseconds }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsTextLongerThanOneThousandCharacters()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "type", Text = new string('x', 1001) }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsPressActionWithUnexpectedTextField()
    {
        var plan = new AutomationPlan { Actions = [new AutomationAction { Type = "press", Key = "ENTER", Text = "unexpected" }] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsNullActionEntry()
    {
        var plan = new AutomationPlan { Actions = [null!] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsNullPlanMessage()
    {
        var plan = new AutomationPlan { Message = null!, Actions = [] };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

}


public sealed class ExecutionBoundaryPolicyTests
{
    [Fact]
    public void RevalidatesClickAgainstCurrentScreenBounds()
    {
        var action = new AutomationAction { Type = "click", X = 1500, Y = 900 };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.ValidateAction(action, 1280, 720));
    }

    [Fact]
    public void RevalidatesSensitiveTextImmediatelyBeforeExecution()
    {
        var action = new AutomationAction { Type = "type", Text = "send email now" };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.ValidateAction(action, 1920, 1080));
    }

    [Fact]
    public void RejectsNullActionAtExecutionBoundary()
    {
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.ValidateAction(null, 1920, 1080));
    }

    [Fact]
    public void RejectsInvalidDisplayBoundsAtExecutionBoundary()
    {
        var action = new AutomationAction { Type = "wait", Milliseconds = 10 };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.ValidateAction(action, 0, 1080));
    }
}


public sealed class TaskCompletionContractTests
{
    [Fact]
    public void RejectsCompletedPlanThatStillContainsActions()
    {
        var plan = new AutomationPlan
        {
            IsComplete = true,
            Actions = [new AutomationAction { Type = "wait", Milliseconds = 1 }]
        };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void AcceptsCompletedPlanWithoutActions()
    {
        var plan = new AutomationPlan { IsComplete = true, Actions = [] };
        SafetyPolicy.Validate(plan, 1920, 1080);
    }
}


public sealed class UiAutomationActionPolicyTests
{
    [Fact]
    public void AcceptsCurrentOutlineElementReference()
    {
        var plan = new AutomationPlan
        {
            Actions = [new AutomationAction { Type = "invoke", ElementId = "e12" }]
        };
        SafetyPolicy.Validate(plan, 1920, 1080);
    }

    [Theory]
    [InlineData("e0")]
    [InlineData("e61")]
    [InlineData("button1")]
    [InlineData("e999")]
    public void RejectsInvalidOutlineElementReference(string elementId)
    {
        var plan = new AutomationPlan
        {
            Actions = [new AutomationAction { Type = "invoke", ElementId = elementId }]
        };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }

    [Fact]
    public void RejectsUnexpectedFieldsOnInvokeAction()
    {
        var plan = new AutomationPlan
        {
            Actions = [new AutomationAction { Type = "invoke", ElementId = "e1", Text = "unexpected" }]
        };
        Assert.Throws<InvalidOperationException>(() => SafetyPolicy.Validate(plan, 1920, 1080));
    }
}


public sealed class CaptureCoordinateMappingTests
{
    [Fact]
    public void MapsDownsampledCoordinatesToHighResolutionDisplay()
    {
        var mapped = ScreenCaptureService.ScaleCapturePoint(960, 540, 1920, 1080, 3840, 2160);
        Assert.Equal((1920, 1080), mapped);
    }

    [Fact]
    public void PreservesCoordinatesWhenCaptureAndDisplaySizesMatch()
    {
        var mapped = ScreenCaptureService.ScaleCapturePoint(640, 360, 1920, 1080, 1920, 1080);
        Assert.Equal((640, 360), mapped);
    }

    [Fact]
    public void RejectsCoordinatesOutsideCapturedImage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScreenCaptureService.ScaleCapturePoint(1920, 0, 1920, 1080, 3840, 2160));
    }
}


public sealed class UpdateServiceTests
{
    [Theory]
    [InlineData("0.1.0.10", "v0.1.0.11", true)]
    [InlineData("0.1.0.11", "v0.1.0.10", false)]
    [InlineData("0.1.0.11", "v0.1.0.11", false)]
    [InlineData("0.1.0.0", "v0.1.0.203", true)]
    [InlineData("invalid", "v0.1.0.203", false)]
    [InlineData("0.1.0.1", "latest", false)]
    public void ComparesReleaseVersionsSafely(string current, string candidate, bool expected)
    {
        Assert.Equal(expected, UpdateService.IsNewerVersion(current, candidate));
    }

    [Theory]
    [InlineData("SHA256  Aster-Setup.exe  0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
        "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef")]
    [InlineData("0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF  Aster-Setup.exe",
        "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef")]
    public void ParsesInstallerSha256(string checksum, string expected)
    {
        Assert.Equal(expected, UpdateService.ParseSha256(checksum));
    }

    [Theory]
    [InlineData("")]
    [InlineData("no checksum available")]
    [InlineData("1234")]
    public void RejectsInvalidInstallerChecksum(string checksum)
    {
        Assert.Throws<InvalidDataException>(() => UpdateService.ParseSha256(checksum));
    }
}
