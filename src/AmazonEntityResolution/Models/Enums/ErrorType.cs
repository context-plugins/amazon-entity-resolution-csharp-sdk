using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The error type for the delete unique ID operation. The SERVICE_ERROR value indicates that an internal service-side problem occurred during the deletion operation. The VALIDATION_ERROR value indicates that the deletion operation couldn't complete because of invalid input parameters or data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorType>))]
public sealed class ErrorType : OpenStringEnum<ErrorType>
{
    private ErrorType(string value) : base(value)
    {
    }

    public static readonly ErrorType ServiceError = new("SERVICE_ERROR");

    public static readonly ErrorType ValidationError = new("VALIDATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onServiceError,
        Func<TResult> onValidationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceError => onServiceError(),
            _ when this == ValidationError => onValidationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceError, Action onValidationError, Action<string> otherwise)
    {
        if (this == ServiceError) onServiceError();
        else if (this == ValidationError) onValidationError();
        else otherwise(Value);
    }
}
