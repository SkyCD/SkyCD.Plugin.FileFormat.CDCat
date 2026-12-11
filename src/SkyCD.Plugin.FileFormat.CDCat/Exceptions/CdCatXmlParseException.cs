using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatXmlParseException(Exception innerException)
    : CdCatMalformedXmlException("the XML document could not be parsed", innerException);
