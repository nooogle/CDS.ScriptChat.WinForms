using System.ComponentModel;

using CDS.ScriptChat.Core;

using Microsoft.Extensions.Logging;

namespace CDS.ScriptChat.WinForms;

/// <summary>
/// A dialogue around <see cref="ScriptChatSettingsPanel"/>: choose a provider and model, enter
/// your own API key, and test that it works.
/// </summary>
/// <remarks>
/// <para>
/// Bring-your-own-key only. The key is written through <see cref="IApiKeyStore"/> if one is set —
/// encrypted under DPAPI for the current Windows user via <see cref="DpapiApiKeyStore"/> — and
/// never reaches the panel's own log.
/// </para>
/// <para>
/// Call <see cref="ShowApplied"/> before showing it. Otherwise a new instance opens on the
/// panel's defaults, and applying it would silently switch a user who had chosen something else.
/// </para>
/// </remarks>
public partial class ScriptChatSettingsForm : Form
{
    /// <summary>Initialises a new instance of the <see cref="ScriptChatSettingsForm"/> class.</summary>
    public ScriptChatSettingsForm()
    {
        InitializeComponent();

        // DialogResult alone only auto-closes a form shown via ShowDialog(); hosts typically
        // keep one instance for the session and show it with Show(), so the button needs an
        // explicit Close() to do anything in that non-modal case too.
        _closeButton.Click += (_, _) => Close();
    }

    /// <summary>Raised when the user applies a configuration that is complete enough to use.</summary>
    public event EventHandler<ScriptChatConfigurationEventArgs>? ConfigurationApplied
    {
        add => _settingsPanel.ConfigurationApplied += value;
        remove => _settingsPanel.ConfigurationApplied -= value;
    }

    /// <summary>Gets or sets where API keys are kept between sessions.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IApiKeyStore? KeyStore
    {
        get => _settingsPanel.KeyStore;
        set => _settingsPanel.KeyStore = value;
    }

    /// <summary>
    /// Gets or sets the factory the settings panel logs through. Set it before
    /// <see cref="KeyStore"/> so the store's own load is logged too.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ILoggerFactory? LoggerFactory
    {
        get => _settingsPanel.LoggerFactory;
        set => _settingsPanel.LoggerFactory = value;
    }

    /// <summary>
    /// Shows the provider and model already in effect, in place of anything entered. Set
    /// <see cref="KeyStore"/> after calling this, so that only the key for this provider is read.
    /// </summary>
    /// <param name="preference">The provider and model in effect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="preference"/> is <see langword="null"/>.</exception>
    public void ShowApplied(ScriptChatProviderPreference preference) => _settingsPanel.ShowApplied(preference);

    /// <inheritdoc/>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);

        // A form shown with ShowDialog() is only hidden by closing it, so anything typed but not
        // applied, a key included, would still be there the next time it opened.
        _settingsPanel.DiscardChanges();
    }
}
