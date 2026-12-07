using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using AmazonEntityResolution.Core.Hooks;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }

    public TimeSpan? Timeout { get; init; }

    public int? MaxRetries { get; init; }
}
