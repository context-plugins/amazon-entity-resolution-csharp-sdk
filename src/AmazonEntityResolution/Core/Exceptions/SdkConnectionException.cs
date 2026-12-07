using System;
using System.Diagnostics.CodeAnalysis;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Core.Exceptions;

public class SdkConnectionException(string message, Exception? innerException = null)
    : SdkException(message, innerException)
{
    [SetsRequiredMembers]
    internal SdkConnectionException(CallContext call, string message, Exception innerException)
        : this(message, innerException)
    {
        Method = call.Method;
        RequestUri = call.RequestUri;
    }
}
