using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The processing mode that determines how Match IDs are generated and results are saved. Each mode provides different levels of accuracy, response time, and completeness of results. If not specified, defaults to CONSISTENT. CONSISTENT: Performs immediate lookup and matching against all existing records, with results saved synchronously. Provides highest accuracy but slower response time. EVENTUAL (shown as Background in the console): Performs initial match ID lookup or generation immediately, with record updates processed asynchronously in the background. Offers faster initial response time, wit
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProcessingType>))]
public sealed class ProcessingType : OpenStringEnum<ProcessingType>
{
    private ProcessingType(string value) : base(value)
    {
    }

    public static readonly ProcessingType Consistent = new("CONSISTENT");

    public static readonly ProcessingType Eventual = new("EVENTUAL");

    public static readonly ProcessingType EventualNoLookup = new("EVENTUAL_NO_LOOKUP");

    public TResult Match<TResult>(Func<TResult> onConsistent,
        Func<TResult> onEventual,
        Func<TResult> onEventualNoLookup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Consistent => onConsistent(),
            _ when this == Eventual => onEventual(),
            _ when this == EventualNoLookup => onEventualNoLookup(),
            _ => otherwise(Value)
        };

    public void Match(Action onConsistent, Action onEventual, Action onEventualNoLookup, Action<string> otherwise)
    {
        if (this == Consistent) onConsistent();
        else if (this == Eventual) onEventual();
        else if (this == EventualNoLookup) onEventualNoLookup();
        else otherwise(Value);
    }
}
