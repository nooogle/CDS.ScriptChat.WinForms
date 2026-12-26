namespace CDS.ScriptChat.Core;

/// <summary>Which way <see cref="ScriptChatController.RecallPrompt"/> steps.</summary>
public enum PromptRecallDirection
{
    /// <summary>Towards the first prompt of the conversation; normally the Up key.</summary>
    Older,

    /// <summary>Towards what the user was typing; normally the Down key.</summary>
    Newer,
}
