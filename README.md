# CdCat Hyper Catalog for SkyCD

Open an HCF (.hcf) catalog from Hyper's CD Catalog as a read-only SkyCD catalog.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **CdCat Hyper Catalog**, and install it. Restart SkyCD, then open the source file in SkyCD.

## Supported formats

HCF (.hcf) is the application-specific catalog format used by Hyper's CD Catalog. [Hyper's CD Catalog homepage](https://cdcat.sourceforge.net/web/uk/index_noframe.html)

The similarly named CDCat command-line CD indexer is a separate project. [CDCat homepage](https://cdcatalog.sourceforge.net)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.CDCat.Tests/SkyCD.Plugin.FileFormat.CDCat.Tests.csproj -c Release

## License

[MIT](LICENSE). See the [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) for the extracted code.
