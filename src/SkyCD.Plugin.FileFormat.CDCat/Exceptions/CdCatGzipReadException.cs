using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatGzipReadException(Exception innerException)
    : CdCatCorruptFileException("GZip stream is corrupt or unreadable", innerException);
