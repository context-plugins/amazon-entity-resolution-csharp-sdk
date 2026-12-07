using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The comparison type. You can either choose ONE_TO_ONE or MANY_TO_MANY as the attributeMatchingModel. If you choose ONE_TO_ONE, the system can only match attributes if the sub-types are an exact match. For example, for the Email attribute type, the system will only consider it a match if the value of the Email field of Profile A matches the value of the Email field of Profile B. If you choose MANY_TO_MANY, the system can match attributes across the sub-types of an attribute type. For example, if the value of the Email field of Profile A matches the value of BusinessEmail field of Profile B, the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeMatchingModelAwsEntityResolutionIdnamespacesApi>))]
public sealed class AttributeMatchingModelAwsEntityResolutionIdnamespacesApi : OpenStringEnum<AttributeMatchingModelAwsEntityResolutionIdnamespacesApi>
{
    private AttributeMatchingModelAwsEntityResolutionIdnamespacesApi(string value) : base(value)
    {
    }

    public static readonly AttributeMatchingModelAwsEntityResolutionIdnamespacesApi OneToOne = new("ONE_TO_ONE");

    public static readonly AttributeMatchingModelAwsEntityResolutionIdnamespacesApi ManyToMany = new("MANY_TO_MANY");

    public TResult Match<TResult>(Func<TResult> onOneToOne,
        Func<TResult> onManyToMany,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneToOne => onOneToOne(),
            _ when this == ManyToMany => onManyToMany(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneToOne, Action onManyToMany, Action<string> otherwise)
    {
        if (this == OneToOne) onOneToOne();
        else if (this == ManyToMany) onManyToMany();
        else otherwise(Value);
    }
}
