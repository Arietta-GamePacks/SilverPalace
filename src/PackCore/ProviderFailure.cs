namespace SilverPalace.Plugin;

public sealed class ProviderFailure : Exception
{
    public const string InvalidRequest = "invalid_request";
    public const string ProviderError = "provider_error";
    public const string Credential = "credential";

    public string Category { get; }
    public string UserMessage { get; }

    public ProviderFailure(string category, string userMessage) : base(userMessage)
    {
        Category = category;
        UserMessage = userMessage;
    }
}
