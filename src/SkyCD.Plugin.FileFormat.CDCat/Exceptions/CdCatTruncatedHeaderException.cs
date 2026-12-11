namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatTruncatedHeaderException()
    : CdCatCorruptFileException("File is empty or truncated.");
