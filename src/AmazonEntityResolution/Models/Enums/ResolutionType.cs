using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of matching workflow to create. Specify one of the following types: RULE_MATCHING: Match records using configurable rule-based criteria ML_MATCHING: Match records using machine learning models PROVIDER: Match records using a third-party matching provider
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionType>))]
public sealed class ResolutionType : OpenStringEnum<ResolutionType>
{
    private ResolutionType(string value) : base(value)
    {
    }

    public static readonly ResolutionType RuleMatching = new("RULE_MATCHING");

    public static readonly ResolutionType MlMatching = new("ML_MATCHING");

    public static readonly ResolutionType Provider = new("PROVIDER");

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
