using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The type of the attribute, selected from a list of values. LiveRamp supports: NAME | NAME_FIRST | NAME_MIDDLE | NAME_LAST | ADDRESS | ADDRESS_STREET1 | ADDRESS_STREET2 | ADDRESS_STREET3 | ADDRESS_CITY | ADDRESS_STATE | ADDRESS_COUNTRY | ADDRESS_POSTALCODE | PHONE | PHONE_NUMBER | EMAIL_ADDRESS | UNIQUE_ID | PROVIDER_ID TransUnion supports: NAME | NAME_FIRST | NAME_LAST | ADDRESS | ADDRESS_CITY | ADDRESS_STATE | ADDRESS_COUNTRY | ADDRESS_POSTALCODE | PHONE_NUMBER | EMAIL_ADDRESS | UNIQUE_ID | IPV4 | IPV6 | MAID Unified ID 2.0 supports: PHONE_NUMBER | EMAIL_ADDRESS | UNIQUE_ID Normalization is o
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsEntityResolutionSchemasApi>))]
public sealed class TypeAwsEntityResolutionSchemasApi : OpenStringEnum<TypeAwsEntityResolutionSchemasApi>
{
    private TypeAwsEntityResolutionSchemasApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsEntityResolutionSchemasApi Name = new("NAME");

    public static readonly TypeAwsEntityResolutionSchemasApi NameFirst = new("NAME_FIRST");

    public static readonly TypeAwsEntityResolutionSchemasApi NameMiddle = new("NAME_MIDDLE");

    public static readonly TypeAwsEntityResolutionSchemasApi NameLast = new("NAME_LAST");

    public static readonly TypeAwsEntityResolutionSchemasApi Address = new("ADDRESS");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressStreet1 = new("ADDRESS_STREET1");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressStreet2 = new("ADDRESS_STREET2");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressStreet3 = new("ADDRESS_STREET3");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressCity = new("ADDRESS_CITY");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressState = new("ADDRESS_STATE");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressCountry = new("ADDRESS_COUNTRY");

    public static readonly TypeAwsEntityResolutionSchemasApi AddressPostalcode = new("ADDRESS_POSTALCODE");

    public static readonly TypeAwsEntityResolutionSchemasApi Phone = new("PHONE");

    public static readonly TypeAwsEntityResolutionSchemasApi PhoneNumber = new("PHONE_NUMBER");

    public static readonly TypeAwsEntityResolutionSchemasApi PhoneCountrycode = new("PHONE_COUNTRYCODE");

    public static readonly TypeAwsEntityResolutionSchemasApi EmailAddress = new("EMAIL_ADDRESS");

    public static readonly TypeAwsEntityResolutionSchemasApi UniqueId = new("UNIQUE_ID");

    public static readonly TypeAwsEntityResolutionSchemasApi Date = new("DATE");

    public static readonly TypeAwsEntityResolutionSchemasApi String = new("STRING");

    public static readonly TypeAwsEntityResolutionSchemasApi ProviderId = new("PROVIDER_ID");

    public static readonly TypeAwsEntityResolutionSchemasApi Ipv4 = new("IPV4");

    public static readonly TypeAwsEntityResolutionSchemasApi Ipv6 = new("IPV6");

    public static readonly TypeAwsEntityResolutionSchemasApi Maid = new("MAID");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onNameFirst,
        Func<TResult> onNameMiddle,
        Func<TResult> onNameLast,
        Func<TResult> onAddress,
        Func<TResult> onAddressStreet1,
        Func<TResult> onAddressStreet2,
        Func<TResult> onAddressStreet3,
        Func<TResult> onAddressCity,
        Func<TResult> onAddressState,
        Func<TResult> onAddressCountry,
        Func<TResult> onAddressPostalcode,
        Func<TResult> onPhone,
        Func<TResult> onPhoneNumber,
        Func<TResult> onPhoneCountrycode,
        Func<TResult> onEmailAddress,
        Func<TResult> onUniqueId,
        Func<TResult> onDate,
        Func<TResult> onString,
        Func<TResult> onProviderId,
        Func<TResult> onIpv4,
        Func<TResult> onIpv6,
        Func<TResult> onMaid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == NameFirst => onNameFirst(),
            _ when this == NameMiddle => onNameMiddle(),
            _ when this == NameLast => onNameLast(),
            _ when this == Address => onAddress(),
            _ when this == AddressStreet1 => onAddressStreet1(),
            _ when this == AddressStreet2 => onAddressStreet2(),
            _ when this == AddressStreet3 => onAddressStreet3(),
            _ when this == AddressCity => onAddressCity(),
            _ when this == AddressState => onAddressState(),
            _ when this == AddressCountry => onAddressCountry(),
            _ when this == AddressPostalcode => onAddressPostalcode(),
            _ when this == Phone => onPhone(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == PhoneCountrycode => onPhoneCountrycode(),
            _ when this == EmailAddress => onEmailAddress(),
            _ when this == UniqueId => onUniqueId(),
            _ when this == Date => onDate(),
            _ when this == String => onString(),
            _ when this == ProviderId => onProviderId(),
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == Maid => onMaid(),
            _ => otherwise(Value)
        };

    public void Match(Action onName,
        Action onNameFirst,
        Action onNameMiddle,
        Action onNameLast,
        Action onAddress,
        Action onAddressStreet1,
        Action onAddressStreet2,
        Action onAddressStreet3,
        Action onAddressCity,
        Action onAddressState,
        Action onAddressCountry,
        Action onAddressPostalcode,
        Action onPhone,
        Action onPhoneNumber,
        Action onPhoneCountrycode,
        Action onEmailAddress,
        Action onUniqueId,
        Action onDate,
        Action onString,
        Action onProviderId,
        Action onIpv4,
        Action onIpv6,
        Action onMaid,
        Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == NameFirst) onNameFirst();
        else if (this == NameMiddle) onNameMiddle();
        else if (this == NameLast) onNameLast();
        else if (this == Address) onAddress();
        else if (this == AddressStreet1) onAddressStreet1();
        else if (this == AddressStreet2) onAddressStreet2();
        else if (this == AddressStreet3) onAddressStreet3();
        else if (this == AddressCity) onAddressCity();
        else if (this == AddressState) onAddressState();
        else if (this == AddressCountry) onAddressCountry();
        else if (this == AddressPostalcode) onAddressPostalcode();
        else if (this == Phone) onPhone();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == PhoneCountrycode) onPhoneCountrycode();
        else if (this == EmailAddress) onEmailAddress();
        else if (this == UniqueId) onUniqueId();
        else if (this == Date) onDate();
        else if (this == String) onString();
        else if (this == ProviderId) onProviderId();
        else if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else if (this == Maid) onMaid();
        else otherwise(Value);
    }
}
