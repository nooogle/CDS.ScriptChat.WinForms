using AwesomeAssertions;

namespace CDS.ScriptChat.Core.Tests;

/// <summary>
/// Stepping back and forth through the prompts of the attached conversation. Which key presses
/// count as a recall is the view's decision, and is tested with each view.
/// </summary>
[TestClass]
[TestCategory("PromptRecall")]
public sealed class PromptRecallTests
{
    [TestMethod]
    public async Task Older_WalksBack_AndStopsAtTheOldest()
    {
        using var controller = await CreateAsync("first", "second");

        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeTrue();
        controller.InputText.Should().Be("second");
        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeTrue();
        controller.InputText.Should().Be("first");
        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeFalse();
        controller.InputText.Should().Be("first");
    }

    [TestMethod]
    public async Task Newer_PastTheNewestPrompt_RestoresTheDraft()
    {
        using var controller = await CreateAsync("first", "second");
        controller.InputText = "half-typed";
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.RecallPrompt(PromptRecallDirection.Older);

        controller.RecallPrompt(PromptRecallDirection.Newer).Should().BeTrue();
        controller.InputText.Should().Be("second");
        controller.RecallPrompt(PromptRecallDirection.Newer).Should().BeTrue();
        controller.InputText.Should().Be("half-typed");
        controller.RecallPrompt(PromptRecallDirection.Newer).Should().BeFalse();
    }

    [TestMethod]
    public async Task Newer_WithNoRecallUnderWay_DoesNothing()
    {
        using var controller = await CreateAsync("first");

        controller.RecallPrompt(PromptRecallDirection.Newer).Should().BeFalse();
    }

    [TestMethod]
    public async Task Older_WithConsecutiveDuplicates_ShowsThePromptOnce()
    {
        using var controller = await CreateAsync("first", "again", "again");

        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.RecallPrompt(PromptRecallDirection.Older);

        controller.InputText.Should().Be("first");
    }

    [TestMethod]
    public async Task EditingARecalledPrompt_MakesItTheNewDraft()
    {
        using var controller = await CreateAsync("first", "second");
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText = "second, tweaked";

        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText.Should().Be("second");
        controller.RecallPrompt(PromptRecallDirection.Newer);

        controller.InputText.Should().Be("second, tweaked");
    }

    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ViewReportingOtherLineEndings_IsNotMistakenForAnEdit(string newLine)
    {
        using var controller = await CreateAsync("first", "one\ntwo");
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText = $"one{newLine}two";

        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText.Should().Be("first");
        controller.RecallPrompt(PromptRecallDirection.Newer);
        controller.RecallPrompt(PromptRecallDirection.Newer);

        controller.InputText.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Sending_StartsRecallAgainFromTheNewest()
    {
        using var controller = await CreateAsync(spareReplies: 1, "first", "second");
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.RecallPrompt(PromptRecallDirection.Older);

        await controller.SendAsync();

        controller.RecallPrompt(PromptRecallDirection.Newer).Should().BeFalse();
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText.Should().Be("first");
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText.Should().Be("second");
    }

    [TestMethod]
    public async Task AttachingAnotherSession_RestoresTheDraftAndForgetsTheOldPrompts()
    {
        using var controller = await CreateAsync("first");
        controller.InputText = "half-typed";
        controller.RecallPrompt(PromptRecallDirection.Older);

        controller.AttachSession(new ScriptChatSession(new FakeChatClient()));

        controller.InputText.Should().Be("half-typed");
        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeFalse();
    }

    [TestMethod]
    public async Task AttachingAnotherSession_KeepsARecalledPromptTheUserHasEdited()
    {
        using var controller = await CreateAsync("first");
        controller.RecallPrompt(PromptRecallDirection.Older);
        controller.InputText = "first, tweaked";

        controller.AttachSession(new ScriptChatSession(new FakeChatClient()));

        controller.InputText.Should().Be("first, tweaked");
    }

    [TestMethod]
    public async Task AfterAFailedTurn_SkipsThePromptAlreadyPutBack()
    {
        using var controller = await CreateAsync("first");
        controller.InputText = "fails";
        await controller.SendAsync();
        controller.InputText.Should().Be("fails");

        controller.RecallPrompt(PromptRecallDirection.Older);

        controller.InputText.Should().Be("first");
    }

    [TestMethod]
    public async Task ResettingTheSessionMidRecall_DoesNotReachForPromptsThatAreGone()
    {
        var session = new ScriptChatSession(new FakeChatClient(FakeChatClient.Text("ok"), FakeChatClient.Text("ok")));
        using var controller = new ScriptChatController { ScriptTextProvider = () => "var x = 1;" };
        controller.AttachSession(session);
        await SendAllAsync(controller, "first", "second");
        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeTrue();

        session.Reset();

        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeFalse();
    }

    [TestMethod]
    public void WithNoSession_DoesNothing()
    {
        using var controller = new ScriptChatController();

        controller.RecallPrompt(PromptRecallDirection.Older).Should().BeFalse();
    }

    private static Task<ScriptChatController> CreateAsync(params string[] prompts) =>
        CreateAsync(spareReplies: 0, prompts);

    private static async Task<ScriptChatController> CreateAsync(int spareReplies, params string[] prompts)
    {
        var replies = Enumerable.Range(0, prompts.Length + spareReplies)
            .Select(_ => FakeChatClient.Text("ok"))
            .ToArray();
        var controller = new ScriptChatController { ScriptTextProvider = () => "var x = 1;" };
        controller.AttachSession(new ScriptChatSession(new FakeChatClient(replies)));
        await SendAllAsync(controller, prompts);
        return controller;
    }

    private static async Task SendAllAsync(ScriptChatController controller, params string[] prompts)
    {
        foreach (var prompt in prompts)
        {
            controller.InputText = prompt;
            await controller.SendAsync();
        }
    }
}
