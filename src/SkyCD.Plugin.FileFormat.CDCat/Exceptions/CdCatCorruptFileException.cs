using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public abstract class CdCatCorruptFileException(string reason, Exception? innerException = null)
    : InvalidOperationException($"CdCat catalog file is corrupt or unreadable: {reason}", innerException);
