using System.Collections.Specialized;
using System.ComponentModel;

using CDS.ScriptChat.Core;

using Microsoft.Extensions.Logging;

namespace CDS.ScriptChat.WinForms;

/// <summary>
/// The script+chat panel: one scrolling transcript of user and assistant turns, an input box,
/// and a send button (D6). Proposed edits render inline as a diff with Accept and Reject.
/// </summary>
/// <remarks>
/// <para>
/// The panel never touches an editor control directly. It reads the script through
/// <see cref="ScriptTextProvider"/> and writes an accepted edit through
/// <see cref="ScriptTextSetter"/>, so the host can back those with Scintilla, a plain
/// <see cref="TextBox"/>, or anything else (D15).
/// </para>
/// <para>
/// Only drawing, keys and focus are handled here. What the panel does is
/// <see cref="ScriptChatController"/>'s job, shared with every other UI (D28).
/// </para>
/// </remarks>
public partial class ScriptChatPanel : UserControl
{
    private static readonly Color s_addedBackColour = Color.FromArgb(223, 245, 226);
    private static readonly Color s_removedBackColour = Color.FromArgb(255, 226, 226);

    /// <summary>Initialises a new instance of the <see cref="ScriptChatPanel"/> class.</summary>
    public ScriptChatPanel()
    {
        InitializeComponent();

        _inputTextBox.TextChanged += (_, _) => Controller.InputText = _inputTextBox.Text;
        Controller.PropertyChanged += OnControllerPropertyChanged;
        Controller.EditAccepted += OnControllerEditAccepted;
        ((INotifyCollectionChanged)Controller.Transcript).CollectionChanged += OnTranscriptChanged;

        _statusLabel.Text = Controller.StatusText;
        UpdateEnabledState();
    }

    /// <summary>
    /// Raised after an accepted edit has been handed to <see cref="ScriptTextSetter"/>, so the
    /// host can react — refocus the editor, mark the document dirty, and so on.
    /// </summary>
    public event EventHandler<ScriptEditAcceptedEventArgs>? EditAccepted;

    /// <summary>
    /// Gets or sets the callback that returns the script currently open in the host's editor.
    /// Called once per turn, so the model always sees the live buffer.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string>? ScriptTextProvider
    {
        get => Controller.ScriptTextProvider;
        set => Controller.ScriptTextProvider = value;
    }

    /// <summary>
    /// Gets or sets the callback that replaces the script in the host's editor. Invoked only
    /// when the user accepts a proposed edit — never automatically (D5).
    /// </summary>
    /// <remarks>
    /// Leaving this unset makes proposals review-only: the diff still renders, but Accept
    /// reports that no editor is wired up rather than silently doing nothing.
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action<string>? ScriptTextSetter
    {
        get => Controller.ScriptTextSetter;
        set => Controller.ScriptTextSetter = value;
    }

    /// <summary>
    /// Gets or sets the factory the panel logs through. <see langword="null"/> — the default —
    /// disables logging.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Also used for the sessions and clients <see cref="Configure"/> builds, so setting this
    /// one property instruments the whole chain: the panel, the conversation, function
    /// invocation, and the provider round-trips, each under its own log category.
    /// </para>
    /// <para>
    /// No prompt, script, response, or API key content is ever logged, at any level (D3, D16,
    /// D17) — this isn't a level a host could accidentally enable, the capability doesn't exist.
    /// </para>
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ILoggerFactory? LoggerFactory
    {
        get => Controller.LoggerFactory;
        set => Controller.LoggerFactory = value;
    }

    /// <summary>Gets a value indicating whether the panel is ready to send a turn.</summary>
    [Browsable(false)]
    public bool IsReady => Controller.IsReady;

    /// <summary>
    /// Gets or sets what the status line says whenever the panel is idle and ready, or
    /// <see langword="null"/> for a plain <c>Ready.</c>.
    /// </summary>
    /// <remarks>
    /// <see cref="Configure"/> sets this to <c>Ready · {provider} · {model}</c>. A host that
    /// builds the chat client itself sets it so its own users see the same thing.
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? ReadyStatus
    {
        get => Controller.ReadyStatus;
        set => Controller.ReadyStatus = value;
    }

    /// <summary>Gets what this panel is a view over, so that <see cref="ScriptChatHostPanel"/> can drive it.</summary>
    internal ScriptChatController Controller { get; } = new();

    /// <summary>
    /// Builds a client and a fresh session from a provider configuration, and attaches it.
    /// This is what the settings panel's applied configuration feeds into, and it is how a
    /// provider or model change takes effect without restarting the host app.
    /// </summary>
    /// <param name="clientOptions">The provider, key, and model to use.</param>
    /// <param name="sessionOptions">
    /// Symbol lookup and orientation blurb for the new session. Pass <see langword="null"/> for
    /// defaults.
    /// </param>
    /// <remarks>
    /// <para>
    /// The conversation starts fresh, because history is not carried across providers (D10).
    /// A configuration that cannot produce a client leaves the panel unavailable with the
    /// reason shown, rather than throwing at the caller.
    /// </para>
    /// <para>
    /// The session inherits this panel's <see cref="LoggerFactory"/> unless
    /// <paramref name="sessionOptions"/> names one of its own, so a host that has set the
    /// panel's factory gets the conversation instrumented without wiring it twice.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="clientOptions"/> is <see langword="null"/>.</exception>
    public void Configure(ScriptChatClientOptions clientOptions, ScriptChatSessionOptions? sessionOptions = null) =>
        Controller.Configure(clientOptions, sessionOptions);

    /// <summary>
    /// Attaches the conversation this panel drives, clearing whatever was shown before.
    /// </summary>
    /// <param name="session">
    /// The session to drive, or <see langword="null"/> to detach — which is how the panel is
    /// left when no API key is configured.
    /// </param>
    /// <remarks>
    /// The caller keeps ownership of the session's chat client. Use <see cref="Configure"/> to
    /// have the panel build and own one instead.
    /// </remarks>
    public void AttachSession(ScriptChatSession? session) => Controller.AttachSession(session);

    /// <summary>
    /// Shows the panel as unavailable — used when no API key is configured, so the feature
    /// reads as switched off rather than broken.
    /// </summary>
    /// <param name="reason">A short explanation to show the user.</param>
    public void SetUnavailable(string reason) => Controller.SetUnavailable(reason);

    /// <summary>Removes every turn from the transcript.</summary>
    public void ClearTranscript() => Controller.ClearTranscript();

    /// <summary>
    /// Handles Up and Down in the input box: steps through this conversation's earlier prompts,
    /// and past the newest one back to whatever the user had typed.
    /// </summary>
    /// <param name="keyData">The key pressed, including any modifiers.</param>
    /// <returns>
    /// <see langword="true"/> if the box's text was replaced; <see langword="false"/> if the key
    /// should keep its normal meaning.
    /// </returns>
    internal bool TryRecallPrompt(Keys keyData)
    {
        if (keyData is not (Keys.Up or Keys.Down))
        {
            return false;
        }

        var older = keyData == Keys.Up;
        return IsCaretOnEdgeLine(first: older)
            && Controller.RecallPrompt(older ? PromptRecallDirection.Older : PromptRecallDirection.Newer);
    }

    internal async Task SendCurrentInputAsync()
    {
        if (await Controller.SendAsync().ConfigureAwait(true))
        {
            // Whether this was sent with Enter or a click on Send, hand focus straight back so
            // the next message can be typed immediately.
            _inputTextBox.Focus();
        }
    }

    private async void OnSendButtonClick(object? sender, EventArgs e)
    {
        await SendCurrentInputAsync().ConfigureAwait(true);
    }

    private async void OnInputTextBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (TryRecallPrompt(e.KeyData))
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            return;
        }

        // Enter sends; Shift+Enter or Ctrl+Enter inserts a newline instead.
        if (e.KeyCode != Keys.Enter || e.Shift || e.Control)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;
        await SendCurrentInputAsync().ConfigureAwait(true);
    }

    private void OnAcceptButtonClick(object? sender, EventArgs e) => Controller.AcceptEdit();

    private void OnRejectButtonClick(object? sender, EventArgs e) => Controller.RejectEdit();

    private void OnControllerEditAccepted(object? sender, ScriptEditAcceptedEventArgs e) =>
        EditAccepted?.Invoke(this, e);

    private void OnControllerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ScriptChatController.InputText):
                ShowInputText();
                break;

            case nameof(ScriptChatController.StatusText):
                _statusLabel.Text = Controller.StatusText;
                break;

            case nameof(ScriptChatController.CanSend):
            case nameof(ScriptChatController.CanDecide):
                UpdateEnabledState();
                break;
        }
    }

    private void OnTranscriptChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                AppendEntry((ChatTranscriptEntry)e.NewItems![0]!);
                break;

            case NotifyCollectionChangedAction.Replace:
                // This transcript can only be appended to (D18), so a decision is a follow-up
                // line rather than a change to the turn already drawn.
                AppendDecision((ChatTranscriptEntry)e.NewItems![0]!);
                break;

            case NotifyCollectionChangedAction.Reset:
                _transcriptTextBox.SetMarkdown(null);
                break;
        }
    }

    /// <summary>
    /// Whether the caret is on the first (or last) line as displayed, counting wrapped lines, so
    /// the arrow keys still move around inside a longer prompt.
    /// </summary>
    private bool IsCaretOnEdgeLine(bool first)
    {
        var caret = first
            ? _inputTextBox.SelectionStart
            : _inputTextBox.SelectionStart + _inputTextBox.SelectionLength;
        var edge = first ? 0 : _inputTextBox.TextLength;

        return _inputTextBox.GetLineFromCharIndex(caret) == _inputTextBox.GetLineFromCharIndex(edge);
    }

    private void ShowInputText()
    {
        // Already showing it means the change came from the user typing, and moving the caret
        // would fight them.
        if (_inputTextBox.Text == Controller.InputText)
        {
            return;
        }

        _inputTextBox.Text = Controller.InputText;
        _inputTextBox.SelectionStart = _inputTextBox.TextLength;
        _inputTextBox.ScrollToCaret();
    }

    /// <summary>Appends one turn — role caption, prose, and a proposal's diff if it has one.</summary>
    private void AppendEntry(ChatTranscriptEntry entry)
    {
        _transcriptTextBox.AppendMarkdown(string.IsNullOrWhiteSpace(entry.Turn.Text)
            ? $"**{entry.Caption}**"
            : $"**{entry.Caption}**\n\n{entry.Turn.Text}");

        if (entry.ProposalChangesNothing)
        {
            _transcriptTextBox.AppendPlainText(string.Empty);
            _transcriptTextBox.AppendMarkdown("*(The proposal is identical to the current script.)*");
            return;
        }

        foreach (var block in entry.DiffBlocks)
        {
            // AppendPlainText never starts its own new paragraph the way AppendMarkdown does, so
            // without this the first line would run straight on from whatever is above it.
            _transcriptTextBox.AppendPlainText(string.Empty);

            foreach (var line in block)
            {
                AppendDiffLine(line);
            }
        }
    }

    private void AppendDiffLine(ScriptDiffLine line)
    {
        var (marker, backColour) = line.Kind switch
        {
            ScriptDiffLineKind.Added => ("+ ", (Color?)s_addedBackColour),
            ScriptDiffLineKind.Removed => ("- ", (Color?)s_removedBackColour),
            _ => ("  ", null),
        };

        _transcriptTextBox.AppendPlainText(marker + line.Text, backColour);
    }

    private void AppendDecision(ChatTranscriptEntry entry) =>
        _transcriptTextBox.AppendMarkdown(entry.Turn.Disposition == EditDisposition.Accepted
            ? "*Edit accepted.*"
            : "*Edit rejected.*");

    private void UpdateEnabledState()
    {
        _sendButton.Enabled = Controller.CanSend;
        _inputTextBox.Enabled = Controller.CanSend;
        _acceptButton.Enabled = Controller.CanDecide;
        _rejectButton.Enabled = Controller.CanDecide;
    }
}
