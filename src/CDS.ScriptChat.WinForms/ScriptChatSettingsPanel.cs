using System.ComponentModel;

using CDS.ScriptChat.Core;

using Microsoft.Extensions.Logging;

namespace CDS.ScriptChat.WinForms;

/// <summary>
/// BYOK onboarding (UC6): choose a provider and model, enter your own API key, and check it
/// works before using it.
/// </summary>
/// <remarks>
/// The key is held only as long as it is on screen, and is written through
/// <see cref="IApiKeyStore"/> — never logged, never put in a status message, and never sent
/// anywhere but the provider's own SDK call (D3). Only drawing is handled here; the behaviour is
/// <see cref="ScriptChatSettingsController"/>'s (D28).
/// </remarks>
public partial class ScriptChatSettingsPanel : UserControl
{
    /// <summary>
    /// Set while the controls are being updated from the controller. Refilling the model list
    /// changes the combo box's text on the way through, which must not be taken for user input.
    /// </summary>
    private bool _showingControllerState;

    /// <summary>Initialises a new instance of the <see cref="ScriptChatSettingsPanel"/> class.</summary>
    public ScriptChatSettingsPanel()
    {
        InitializeComponent();

        ShowControllerState(() =>
        {
            foreach (var provider in Controller.Providers)
            {
                _providerComboBox.Items.Add(provider);
            }

            _providerComboBox.SelectedItem = Controller.SelectedProvider;
            ShowModels();
        });

        _modelComboBox.TextChanged += OnModelTextChanged;
        _apiKeyTextBox.TextChanged += (_, _) => Controller.ApiKey = _apiKeyTextBox.Text;

        Controller.PropertyChanged += OnControllerPropertyChanged;
        Controller.ConfigurationApplied += OnControllerConfigurationApplied;
    }

    /// <summary>
    /// Raised when the user applies a configuration that is complete enough to use.
    /// </summary>
    public event EventHandler<ScriptChatConfigurationEventArgs>? ConfigurationApplied;

    /// <summary>
    /// Gets or sets where API keys are kept between sessions. Leave unset to keep the entered key
    /// in memory only, until the provider is changed.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IApiKeyStore? KeyStore
    {
        get => Controller.KeyStore;
        set => Controller.KeyStore = value;
    }

    /// <summary>
    /// Gets or sets the factory the panel logs through, including the connection test it runs.
    /// <see langword="null"/> — the default — disables logging.
    /// </summary>
    /// <remarks>
    /// Never receives key material at any level, only a key's length (D3). Set this before
    /// <see cref="KeyStore"/> if you want the store's own load to be logged.
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ILoggerFactory? LoggerFactory
    {
        get => Controller.LoggerFactory;
        set => Controller.LoggerFactory = value;
    }

    /// <summary>Gets the provider currently selected.</summary>
    [Browsable(false)]
    public ScriptChatProvider SelectedProvider => Controller.SelectedProvider;

    /// <summary>Gets the model ID currently entered or selected.</summary>
    [Browsable(false)]
    public string SelectedModelId => Controller.ModelId.Trim();

    /// <summary>
    /// Gets a value indicating whether a key is present for the selected provider — without
    /// exposing the key itself.
    /// </summary>
    [Browsable(false)]
    public bool HasApiKey => Controller.HasApiKey;

    /// <summary>Gets what this panel is a view over.</summary>
    internal ScriptChatSettingsController Controller { get; } = new();

    /// <summary>
    /// Builds the client options from what is currently on screen.
    /// </summary>
    /// <returns>The options, ready for <see cref="ScriptChatClientFactory.Create(ScriptChatClientOptions, ILoggerFactory?)"/>.</returns>
    /// <exception cref="InvalidOperationException">No API key or model has been entered.</exception>
    public ScriptChatClientOptions BuildClientOptions() => Controller.BuildClientOptions();

    /// <summary>
    /// Shows the provider and model already in effect, in place of anything entered. Set
    /// <see cref="KeyStore"/> after calling this, so that only the key for this provider is read.
    /// </summary>
    /// <param name="preference">The provider and model in effect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="preference"/> is <see langword="null"/>.</exception>
    public void ShowApplied(ScriptChatProviderPreference preference) => Controller.ShowApplied(preference);

    /// <summary>
    /// Puts back the provider, model and key last applied. A host showing this panel in a
    /// dialogue of its own calls this when the dialogue closes.
    /// </summary>
    public void DiscardChanges() => Controller.DiscardChanges();

    private void OnControllerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ScriptChatSettingsController.SelectedProvider):
                ShowControllerState(() => _providerComboBox.SelectedItem = Controller.SelectedProvider);
                break;

            case nameof(ScriptChatSettingsController.ModelIds):
                ShowControllerState(ShowModels);
                break;

            case nameof(ScriptChatSettingsController.ModelId) when _modelComboBox.Text != Controller.ModelId:
                ShowControllerState(() => _modelComboBox.Text = Controller.ModelId);
                break;

            case nameof(ScriptChatSettingsController.ApiKey) when _apiKeyTextBox.Text != Controller.ApiKey:
                _apiKeyTextBox.Text = Controller.ApiKey;
                break;

            case nameof(ScriptChatSettingsController.StatusText):
                _statusLabel.Text = Controller.StatusText;
                break;

            case nameof(ScriptChatSettingsController.IsBusy):
                _applyButton.Enabled = !Controller.IsBusy;
                _testButton.Enabled = !Controller.IsBusy;
                _forgetKeyButton.Enabled = !Controller.IsBusy;
                break;
        }
    }

    private void OnControllerConfigurationApplied(object? sender, ScriptChatConfigurationEventArgs e) =>
        ConfigurationApplied?.Invoke(this, e);

    private void OnProviderSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_showingControllerState && _providerComboBox.SelectedItem is ScriptChatProvider provider)
        {
            Controller.SelectedProvider = provider;
        }
    }

    private void OnModelTextChanged(object? sender, EventArgs e)
    {
        if (!_showingControllerState)
        {
            Controller.ModelId = _modelComboBox.Text;
        }
    }

    private void OnApplyButtonClick(object? sender, EventArgs e) => Controller.Apply();

    private async void OnTestButtonClick(object? sender, EventArgs e)
    {
        await Controller.TestConnectionAsync().ConfigureAwait(true);
    }

    private void OnForgetKeyButtonClick(object? sender, EventArgs e) => Controller.ForgetKey();

    private void ShowModels()
    {
        _modelComboBox.BeginUpdate();
        try
        {
            _modelComboBox.Items.Clear();
            foreach (var modelId in Controller.ModelIds)
            {
                _modelComboBox.Items.Add(modelId);
            }
        }
        finally
        {
            _modelComboBox.EndUpdate();
        }

        // Clearing the items can take the text with them.
        _modelComboBox.Text = Controller.ModelId;

        // The combo box adopts the casing of a matching item, and what is applied must be what
        // is on screen.
        Controller.ModelId = _modelComboBox.Text;
    }

    private void ShowControllerState(Action show)
    {
        var alreadyShowing = _showingControllerState;
        _showingControllerState = true;
        try
        {
            show();
        }
        finally
        {
            _showingControllerState = alreadyShowing;
        }
    }
}
