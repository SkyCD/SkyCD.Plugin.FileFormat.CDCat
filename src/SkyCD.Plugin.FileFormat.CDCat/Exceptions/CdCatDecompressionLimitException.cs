using System;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

/// <summary>
/// Thrown when decompressing a CdCat file exceeds the maximum allowed decompressed size limit.
/// </summary>
public sealed class CdCatDecompressionLimitException(long limitBytes)
    : InvalidOperationException($"Decompressed CdCat stream exceeded maximum allowed limit of {limitBytes} bytes."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [limitBytes];
}
