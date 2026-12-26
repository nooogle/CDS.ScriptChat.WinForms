namespace CDS.ScriptChat.Core;

/// <summary>
/// One entry in <see cref="ScriptChatController.Transcript"/>: a turn, with everything a view
/// needs to draw it already worked out.
/// </summary>
/// <remarks>
/// A class rather than a record so that it has no generated <see cref="object.ToString"/> that
/// would print the conversation into a log (D17).
/// </remarks>
public sealed class ChatTranscriptEntry
{
    private ChatTranscriptEntry(ChatTurn turn, IReadOnlyList<IReadOnlyList<ScriptDiffLine>> diffBlocks, bool isError)
    {
        Turn = turn;
        DiffBlocks = diffBlocks;
        IsError = isError;
        Caption = BuildCaption(turn);
    }

    /// <summary>Gets the turn this entry shows.</summary>
    public ChatTurn Turn { get; }

    /// <summary>
    /// Gets the heading: who is speaking and, for a proposed edit, what became of it and its
    /// summary.
    /// </summary>
    public string Caption { get; }

    /// <summary>Gets a value indicating whether this entry reports a failed turn.</summary>
    public bool IsError { get; }

    /// <summary>
    /// Gets the proposed edit as diff lines: one block for a full replacement, one per hunk for a
    /// patch. Empty when no edit was proposed, or when <see cref="ProposalChangesNothing"/>.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<ScriptDiffLine>> DiffBlocks { get; }

    /// <summary>
    /// Gets a value indicating whether an edit was proposed that is identical to the script it
    /// was proposed for, so there is no diff to show.
    /// </summary>
    public bool ProposalChangesNothing => Turn.HasProposedEdit && DiffBlocks.Count == 0;

    /// <summary>Builds the entry for a turn.</summary>
    /// <param name="turn">The turn to show.</param>
    /// <param name="baselineScript">The script the turn was sent with, which a full replacement is compared to.</param>
    /// <returns>The entry.</returns>
    internal static ChatTranscriptEntry ForTurn(ChatTurn turn, string baselineScript) =>
        new(turn, BuildDiffBlocks(turn, baselineScript), isError: false);

    /// <summary>Builds the entry that reports a failed turn.</summary>
    /// <param name="message">What to tell the user.</param>
    /// <returns>The entry.</returns>
    internal static ChatTranscriptEntry ForFailure(string message) =>
        new(new ChatTurn { Role = ChatTurnRole.Assistant, Text = message }, [], isError: true);

    private static IReadOnlyList<IReadOnlyList<ScriptDiffLine>> BuildDiffBlocks(ChatTurn turn, string baselineScript)
    {
        if (turn.ProposedCode is not null)
        {
            var diff = ScriptDiff.Compute(baselineScript, turn.ProposedCode);
            return ScriptDiff.HasChanges(diff) ? [diff] : [];
        }

        return turn.ProposedHunks is null ? [] : [.. turn.ProposedHunks.Select(BuildHunkBlock)];
    }

    private static IReadOnlyList<ScriptDiffLine> BuildHunkBlock(ScriptEditHunk hunk) =>
    [
        .. SplitLines(hunk.OldText).Select(line => new ScriptDiffLine(ScriptDiffLineKind.Removed, line)),
        .. SplitLines(hunk.NewText).Select(line => new ScriptDiffLine(ScriptDiffLineKind.Added, line)),
    ];

    private static string[] SplitLines(string text) => text.ReplaceLineEndings("\n").Split('\n');

    private static string BuildCaption(ChatTurn turn)
    {
        var speaker = turn.Role == ChatTurnRole.User ? "You" : "Assistant";

        if (!turn.HasProposedEdit)
        {
            return speaker;
        }

        var state = turn.Disposition switch
        {
            EditDisposition.Accepted => "edit accepted",
            EditDisposition.Rejected => "edit rejected",
            _ => "proposed an edit",
        };

        var summary = string.IsNullOrWhiteSpace(turn.EditSummary) ? null : $" — {turn.EditSummary}";
        return $"{speaker} · {state}{summary}";
    }
}
