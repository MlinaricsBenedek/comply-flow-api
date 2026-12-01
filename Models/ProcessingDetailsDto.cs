namespace comply_flow_api.Models;

/// <summary>Stored records associated with a processing.</summary>
public sealed record ProcessingDetailsDto(
    ProcessingRecordDto Processing,
    MessageRecordDto Message,
    ConversationRecordDto? Conversation,
    ConfigurationRecordDto? Configuration,
    PreProcessingRecordDto? PreProcessing,
    RulesRecordDto? Rules,
    ResponsePlanRecordDto? ResponsePlan,
    ResponseRecordDto? Response,
    IReadOnlyList<EvaluationResultRecordDto>? EvaluationResults,
    IReadOnlyList<MessageRecordDto>? Messages);

/// <summary>Stored processing fields.</summary>
public sealed record ProcessingRecordDto(
    int Id, int ConversationId, int InputMessageId, int ConfigurationId,
    string Status, string? ErrorType, string? ErrorMessage,
    DateTimeOffset CreatedAt, DateTimeOffset? StartedAt, DateTimeOffset? FinishedAt);

/// <summary>Stored message fields.</summary>
public sealed record MessageRecordDto(
    int Id, int ConversationId, string Role, string Content, DateTimeOffset CreatedAt, int? ProcessingId);

/// <summary>Stored conversation fields.</summary>
public sealed record ConversationRecordDto(int Id, string? Title, string Status, DateTimeOffset CreatedAt);

/// <summary>Stored configuration fields.</summary>
public sealed record ConfigurationRecordDto(
    int Id, string Name, string Bank, string GenerationMode, string? TemplateVersion,
    string? PromptVersion, string? ModelName, string? ModelParametersJson,
    int? RetrievalTopK, double? RetrievalMinSimilarity, DateTimeOffset CreatedAt);

/// <summary>Stored preprocessing fields.</summary>
public sealed record PreProcessingRecordDto(
    int Id, int ProcessingId, string CleanedText, string CaseType, string StructuredCaseStateJson);

/// <summary>Stored rule evaluation fields.</summary>
public sealed record RulesRecordDto(
    int Id, int ProcessingId, string Decision, string Reason, string Bank, string EvaluationTraceJson);

/// <summary>Stored response plan fields.</summary>
public sealed record ResponsePlanRecordDto(
    int Id, int ProcessingId, string Decision, string Reason, string RequiredElementsJson,
    string ResponseStructureJson, string SourcesJson);

/// <summary>Stored generated response fields.</summary>
public sealed record ResponseRecordDto(
    int Id, int ProcessingId, string GenerationMode, string ResponseText, string? TemplateVersion,
    string? PromptVersion, string? ModelName, string? ModelParametersJson, string? InputContextJson,
    string? RagSourcesJson, int ProcessingTimeMs);

/// <summary>Stored evaluation result fields.</summary>
public sealed record EvaluationResultRecordDto(
    int Id, int ProcessingId, string Metric, decimal Score, string Unit, string? Comment);
