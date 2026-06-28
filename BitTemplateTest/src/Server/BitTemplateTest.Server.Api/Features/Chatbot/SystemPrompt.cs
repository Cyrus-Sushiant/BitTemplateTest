using BitTemplateTest.Shared.Features.Chatbot;

namespace BitTemplateTest.Server.Api.Features.Chatbot;

public class SystemPrompt
{
    public Guid Id { get; set; }

    public PromptKind PromptKind { get; set; }

    [Required]
    public string? Markdown { get; set; }

    public long Version { get; set; }
}
