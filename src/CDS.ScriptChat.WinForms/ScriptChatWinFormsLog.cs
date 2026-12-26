using CDS.ScriptChat.Core;

using Microsoft.Extensions.Logging;

namespace CDS.ScriptChat.WinForms;

/// <summary>
/// Every log message the WinForms layer emits, as compile-time generated
/// <see cref="LoggerMessage"/> methods.
/// </summary>
/// <remarks>
/// <para>
/// 2100–2199 is the settings panel, plus 2205, a key store failure it reports. Every other ID
/// belongs to the core library.
/// </para>
/// <para>
/// The same discipline applies here as in the core library (D16, D17): no user or model
/// content is ever logged, at any level. API key material appears at no level at
/// all — not its value, not a prefix, not a hash (D3). Where a key's presence matters, its
/// length is logged instead, which is enough to tell a truncated paste from a wrong key.
/// </para>
/// </remarks>
internal static partial class ScriptChatWinFormsLog
{
    [LoggerMessage(
        EventId = 2100,
        EventName = "ProviderSelectionChanged",
        Level = LogLevel.Information,
        Message = "Provider selection changed to {Provider}. Model={ModelId} HasStoredKey={HasStoredKey}")]
    public static partial void ProviderSelectionChanged(
        this ILogger logger,
        ScriptChatProvider provider,
        string modelId,
        bool hasStoredKey);

    [LoggerMessage(
        EventId = 2101,
        EventName = "ConfigurationApplied",
        Level = LogLevel.Information,
        Message = "Configuration applied. Provider={Provider} Model={ModelId} ApiKeyLength={ApiKeyLength}")]
    public static partial void ConfigurationApplied(
        this ILogger logger,
        ScriptChatProvider provider,
        string modelId,
        int apiKeyLength);

    [LoggerMessage(
        EventId = 2102,
        EventName = "ConfigurationIncomplete",
        Level = LogLevel.Warning,
        Message = "Configuration is incomplete and was not applied: {Reason}")]
    public static partial void ConfigurationIncomplete(this ILogger logger, string reason);

    [LoggerMessage(
        EventId = 2110,
        EventName = "ConnectionTestStarted",
        Level = LogLevel.Information,
        Message = "Testing the {Provider} connection with model {ModelId}.")]
    public static partial void ConnectionTestStarted(
        this ILogger logger,
        ScriptChatProvider provider,
        string modelId);

    [LoggerMessage(
        EventId = 2111,
        EventName = "ConnectionTestSucceeded",
        Level = LogLevel.Information,
        Message = "Connection test succeeded in {ElapsedMs}ms. Provider={Provider} ReplyLength={ReplyLength}")]
    public static partial void ConnectionTestSucceeded(
        this ILogger logger,
        long elapsedMs,
        ScriptChatProvider provider,
        int replyLength);

    [LoggerMessage(
        EventId = 2112,
        EventName = "ConnectionTestFailed",
        Level = LogLevel.Error,
        Message = "Connection test failed after {ElapsedMs}ms. Provider={Provider}")]
    public static partial void ConnectionTestFailed(
        this ILogger logger,
        Exception exception,
        long elapsedMs,
        ScriptChatProvider provider);

    [LoggerMessage(
        EventId = 2120,
        EventName = "ModelListFetched",
        Level = LogLevel.Information,
        Message = "Fetched the {Provider} model list in {ElapsedMs}ms. ModelCount={ModelCount}")]
    public static partial void ModelListFetched(
        this ILogger logger,
        ScriptChatProvider provider,
        long elapsedMs,
        int modelCount);

    [LoggerMessage(
        EventId = 2121,
        EventName = "ModelListFetchFailed",
        Level = LogLevel.Warning,
        Message = "Could not fetch the {Provider} model list after {ElapsedMs}ms; keeping the built-in list.")]
    public static partial void ModelListFetchFailed(
        this ILogger logger,
        Exception exception,
        ScriptChatProvider provider,
        long elapsedMs);

    [LoggerMessage(
        EventId = 2205,
        EventName = "ApiKeyStoreFailed",
        Level = LogLevel.Error,
        Message = "The API key store failed while trying to {Operation} the {Provider} key.")]
    public static partial void ApiKeyStoreFailed(
        this ILogger logger,
        Exception exception,
        string operation,
        ScriptChatProvider provider);
}
