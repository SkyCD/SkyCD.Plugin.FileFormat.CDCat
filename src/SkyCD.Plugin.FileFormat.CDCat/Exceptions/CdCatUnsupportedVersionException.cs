using System;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

/// <summary>
/// Thrown when a CdCat catalog specifies a version greater than the maximum supported version (2.1).
/// </summary>
public sealed class CdCatUnsupportedVersionException(string? version = null)
    : InvalidOperationException(
        string.IsNullOrWhiteSpace(version)
            ? "Unsupported CdCat catalog version. Supported versions are up to 2.1."
            : $"Unsupported CdCat catalog version '{version}'. Supported versions are up to 2.1."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } =
        [string.IsNullOrWhiteSpace(version) ? "?" : version];
}
