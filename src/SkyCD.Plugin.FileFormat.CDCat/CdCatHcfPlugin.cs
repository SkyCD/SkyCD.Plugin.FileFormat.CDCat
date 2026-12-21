using System;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.CDCat.Parsing;

namespace SkyCD.Plugin.FileFormat.CDCat;

/// <summary>
/// File format capability plugin for importing CdCat .hcf (Hyper Catalog File) catalogs.
/// </summary>
public sealed class CdCatHcfPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "cdcat-hcf",
            DisplayName: "CdCat Catalog (*.hcf)",
            Extensions: [".hcf"],
            MimeTypes: ["application/x-cdcat", "application/x-hcf", "application/gzip"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a CdCat catalog (.hcf gzip or XML).
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            var header = new byte[2];
            var bytesRead = stream.Read(header, 0, 2);
            if (bytesRead < 2)
            {
                return false;
            }

            var isGzip = (header[0] == 0x1F && header[1] == 0x8B);

            if (stream.CanSeek)
            {
                stream.Position = initialPosition;
            }

            Stream? gzipToDispose = null;
            Stream targetStream;
            if (isGzip)
            {
                gzipToDispose = new GZipStream(stream, CompressionMode.Decompress, leaveOpen: true);
                targetStream = gzipToDispose;
            }
            else
            {
                targetStream = stream;
            }

            try
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 64 * 1024,
                    IgnoreComments = true,
                    IgnoreWhitespace = true,
                    IgnoreProcessingInstructions = true
                };

                using var xmlReader = XmlReader.Create(targetStream, settings);
                while (xmlReader.Read())
                {
                    if (xmlReader.NodeType == XmlNodeType.Element)
                    {
                        if (string.Equals(xmlReader.LocalName, "datafile", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }

                        if (string.Equals(xmlReader.LocalName, "catalog", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }

                        return false;
                    }
                }
            }
            finally
            {
                gzipToDispose?.Dispose();
            }

            return false;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string path,
        Dictionary<string, object?> metadata,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = File.OpenRead(path);
        var document = await Task.Run(() => CdCatHcfParser.Parse(
            source,
            CdCatHcfParser.DefaultMaxDecompressedBytes,
            progress: null,
            cancellationToken), cancellationToken).ConfigureAwait(false);

        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogItem((string)row["nodeId"]!, (string)row["name"]!, row["kind"] switch
            {
                "media" => CatalogItemKind.Media,
                "folder" => CatalogItemKind.Folder,
                _ => CatalogItemKind.File
            })
            {
                ParentId = (string?)row["parentId"],
                Size = long.Parse((string)row["sizeBytes"]!, CultureInfo.InvariantCulture),
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection((Dictionary<string, object?>)row["properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
