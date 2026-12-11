using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatHeaderReadException(Exception innerException)
    : CdCatCorruptFileException("the header could not be read", innerException);
