using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public abstract class CdCatMalformedXmlException(string reason, Exception? innerException = null)
    : InvalidOperationException($"CdCat catalog XML is malformed: {reason}", innerException);
