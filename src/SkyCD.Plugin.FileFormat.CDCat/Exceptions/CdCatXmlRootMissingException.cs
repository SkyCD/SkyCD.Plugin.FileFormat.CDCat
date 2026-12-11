namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatXmlRootMissingException()
    : CdCatMalformedXmlException("Catalog XML has no root element.");
