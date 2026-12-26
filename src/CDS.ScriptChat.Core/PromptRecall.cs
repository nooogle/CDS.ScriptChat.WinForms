namespace CDS.ScriptChat.Core;

/// <summary>
/// Steps through a conversation's earlier prompts, and past the newest one back to whatever the
/// user had typed.
/// </summary>
/// <remarks>
/// Reads the session's own turns rather than keeping a history, so it can never disagree with the
/// transcript and adds no store of prompts (D17).
/// </remarks>
internal sealed class PromptRecall
{
    /// <summary>
    /// Index of the turn last recalled, or <see langword="null"/> while the input holds the
    /// user's own text.
    /// </summary>
    private int? _index;

    /// <summary>The prompt as recalled, so that an edit to it can be told apart.</summary>
    private string _recalledText = string.Empty;

    /// <summary>What the user had typed before recall began. Held in memory only (D17).</summary>
    private string _draft = string.Empty;

    /// <summary>Forgets the recall under way, leaving the input as it is.</summary>
    public void Reset()
    {
        _index = null;
        _recalledText = string.Empty;
        _draft = string.Empty;
    }

    /// <summary>
    /// Ends the recall because the conversation is being replaced.
    /// </summary>
    /// <param name="currentText">What the input holds now.</param>
    /// <returns>
    /// What the input should hold next: an unedited recalled prompt belongs to the old
    /// conversation, so the draft comes back; anything else is the user's own and stays.
    /// </returns>
    public string Abandon(string currentText)
    {
        var next = _index is not null && !IsEdited(currentText) ? _draft : currentText;
        Reset();
        return next;
    }

    /// <summary>Moves one prompt older or newer.</summary>
    /// <param name="direction">Which way to step.</param>
    /// <param name="turns">The conversation's turns, oldest first.</param>
    /// <param name="currentText">What the input holds now.</param>
    /// <returns>The text to show, or <see langword="null"/> when there is nowhere to step to.</returns>
    public string? Step(PromptRecallDirection direction, IReadOnlyList<ChatTurn> turns, string currentText)
    {
        // An edited recall is the user's own text now, so it becomes the draft.
        if (_index is not null && IsEdited(currentText))
        {
            Reset();
        }

        var older = direction == PromptRecallDirection.Older;
        if (!older && _index is null)
        {
            return null;
        }

        var step = older ? -1 : 1;

        // The host can reset the session underneath us, so never trust the index to be in range.
        var start = Math.Min(_index ?? turns.Count, turns.Count);

        for (var i = start + step; i >= 0 && i < turns.Count; i += step)
        {
            if (turns[i] is not { Role: ChatTurnRole.User, Text: { Length: > 0 } text })
            {
                continue;
            }

            // Skipping whatever is already showing covers repeated prompts, and the prompt a
            // failed turn has just put back.
            var prompt = text.ReplaceLineEndings();
            if (prompt == currentText.ReplaceLineEndings())
            {
                continue;
            }

            if (_index is null)
            {
                _draft = currentText;
            }

            _index = i;
            _recalledText = prompt;
            return prompt;
        }

        if (older)
        {
            return null;
        }

        var draft = _draft;
        Reset();
        return draft;
    }

    // Text boxes differ in the line endings they hand back, which is not an edit by the user.
    private bool IsEdited(string currentText) => currentText.ReplaceLineEndings() != _recalledText;
}
