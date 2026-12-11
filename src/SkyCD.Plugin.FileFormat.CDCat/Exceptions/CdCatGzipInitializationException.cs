using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatGzipInitializationException(Exception innerException)
    : CdCatCorruptFileException("GZip decompression could not be initialized", innerException);
