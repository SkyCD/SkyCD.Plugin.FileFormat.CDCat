namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatNonSeekableStreamException()
    : CdCatCorruptFileException("Stream does not support seeking.");
