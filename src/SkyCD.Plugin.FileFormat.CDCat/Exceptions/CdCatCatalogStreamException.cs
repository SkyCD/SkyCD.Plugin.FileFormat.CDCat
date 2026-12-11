using System;

namespace SkyCD.Plugin.FileFormat.CDCat.Exceptions;

public sealed class CdCatCatalogStreamException(Exception innerException)
    : CdCatCorruptFileException("the catalog stream is corrupt or unreadable", innerException);
