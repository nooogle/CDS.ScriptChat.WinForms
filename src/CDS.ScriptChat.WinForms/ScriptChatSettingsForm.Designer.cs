namespace CDS.ScriptChat.WinForms;

partial class ScriptChatSettingsForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        _settingsPanel = new CDS.ScriptChat.WinForms.ScriptChatSettingsPanel();
        _closePanel = new System.Windows.Forms.FlowLayoutPanel();
        _closeButton = new System.Windows.Forms.Button();
        _closePanel.SuspendLayout();
        SuspendLayout();
        //
        // _settingsPanel
        //
        _settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        _settingsPanel.Location = new System.Drawing.Point(12, 12);
        _settingsPanel.Name = "_settingsPanel";
        _settingsPanel.Size = new System.Drawing.Size(436, 205);
        _settingsPanel.TabIndex = 0;
        //
        // _closePanel
        //
        _closePanel.AutoSize = true;
        _closePanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        _closePanel.Controls.Add(_closeButton);
        _closePanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        _closePanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        _closePanel.Location = new System.Drawing.Point(12, 217);
        _closePanel.Name = "_closePanel";
        _closePanel.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
        _closePanel.Size = new System.Drawing.Size(436, 31);
        _closePanel.TabIndex = 1;
        //
        // _closeButton
        //
        _closeButton.AutoSize = true;
        _closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        _closeButton.Location = new System.Drawing.Point(350, 3);
        _closeButton.Name = "_closeButton";
        _closeButton.Size = new System.Drawing.Size(75, 25);
        _closeButton.TabIndex = 0;
        _closeButton.Text = "Close";
        _closeButton.UseVisualStyleBackColor = true;
        //
        // ScriptChatSettingsForm
        //
        AcceptButton = _closeButton;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = _closeButton;
        ClientSize = new System.Drawing.Size(460, 260);
        Controls.Add(_settingsPanel);
        Controls.Add(_closePanel);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new System.Drawing.Size(420, 270);
        Name = "ScriptChatSettingsForm";
        Padding = new System.Windows.Forms.Padding(12);
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "AI Script Chat Settings";
        _closePanel.ResumeLayout(false);
        _closePanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private CDS.ScriptChat.WinForms.ScriptChatSettingsPanel _settingsPanel;
    private System.Windows.Forms.FlowLayoutPanel _closePanel;
    private System.Windows.Forms.Button _closeButton;
}
