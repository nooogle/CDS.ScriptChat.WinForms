namespace CDS.ScriptChat.WinForms;

public partial class ScriptChatHostPanel
{
    private TableLayoutPanel _headerPanel = null!;
    private ComboBox _targetSelector = null!;
    private Button _newConversationButton = null!;
    private Button _settingsButton = null!;
    private ScriptChatPanel _chatPanel = null!;

    private void InitializeComponent()
    {
        _headerPanel = new TableLayoutPanel();
        _targetSelector = new ComboBox();
        _newConversationButton = new Button();
        _settingsButton = new Button();
        _chatPanel = new ScriptChatPanel();
        _headerPanel.SuspendLayout();
        SuspendLayout();
        //
        // _headerPanel
        //
        _headerPanel.AutoSize = true;
        _headerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerPanel.ColumnCount = 3;
        _headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _headerPanel.Controls.Add(_targetSelector, 0, 0);
        _headerPanel.Controls.Add(_newConversationButton, 1, 0);
        _headerPanel.Controls.Add(_settingsButton, 2, 0);
        _headerPanel.Dock = DockStyle.Top;
        _headerPanel.Location = new Point(0, 0);
        _headerPanel.Name = "_headerPanel";
        _headerPanel.RowCount = 1;
        _headerPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerPanel.Size = new Size(400, 31);
        _headerPanel.TabIndex = 0;
        //
        // _targetSelector
        //
        _targetSelector.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _targetSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _targetSelector.Location = new Point(3, 4);
        _targetSelector.Name = "_targetSelector";
        _targetSelector.Size = new Size(192, 23);
        _targetSelector.TabIndex = 0;
        //
        // _newConversationButton
        //
        _newConversationButton.AutoSize = true;
        _newConversationButton.Location = new Point(201, 3);
        _newConversationButton.Name = "_newConversationButton";
        _newConversationButton.Size = new Size(110, 25);
        _newConversationButton.TabIndex = 1;
        _newConversationButton.Text = "New conversation";
        _newConversationButton.UseVisualStyleBackColor = true;
        //
        // _settingsButton
        //
        _settingsButton.AutoSize = true;
        _settingsButton.Location = new Point(317, 3);
        _settingsButton.Name = "_settingsButton";
        _settingsButton.Size = new Size(80, 25);
        _settingsButton.TabIndex = 2;
        _settingsButton.Text = "Settings...";
        _settingsButton.UseVisualStyleBackColor = true;
        //
        // _chatPanel
        //
        _chatPanel.Dock = DockStyle.Fill;
        _chatPanel.Location = new Point(0, 31);
        _chatPanel.Name = "_chatPanel";
        _chatPanel.Size = new Size(400, 569);
        _chatPanel.TabIndex = 1;
        //
        // ScriptChatHostPanel
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(_chatPanel);
        Controls.Add(_headerPanel);
        Name = "ScriptChatHostPanel";
        Size = new Size(400, 600);
        _headerPanel.ResumeLayout(false);
        _headerPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _controller.Dispose();

            // Kept for the session by UseStoredKey rather than created per use, so it remembers
            // the provider and model the user picked; nothing else disposes it.
            _settingsForm?.Dispose();
        }

        base.Dispose(disposing);
    }
}
