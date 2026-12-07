using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The method that has been specified for data matching, either using matching provided by Entity Resolution or through a provider service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionTypeMatchingWorkflowSummary>))]
public sealed class ResolutionTypeMatchingWorkflowSummary : OpenStringEnum<ResolutionTypeMatchingWorkflowSummary>
{
    private ResolutionTypeMatchingWorkflowSummary(string value) : base(value)
    {
    }

    public static readonly ResolutionTypeMatchingWorkflowSummary RuleMatching = new("RULE_MATCHING");

    public static readonly ResolutionTypeMatchingWorkflowSummary MlMatching = new("ML_MATCHING");

    public static readonly ResolutionTypeMatchingWorkflowSummary Provider = new("PROVIDER");

    public TResult Match<TResult>(Func<TResult> onRuleMatching,
        Func<TResult> onMlMatching,
        Func<TResult> onProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RuleMatching => onRuleMatching(),
            _ when this == MlMatching => onMlMatching(),
            _ when this == Provider => onProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onRuleMatching, Action onMlMatching, Action onProvider, Action<string> otherwise)
    {
        if (this == RuleMatching) onRuleMatching();
        else if (this == MlMatching) onMlMatching();
        else if (this == Provider) onProvider();
        else otherwise(Value);
    }
}
