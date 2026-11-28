# CdCat Hyper Catalog for SkyCD

Open a Hyper's CD Catalog (.hcf) file as a read-only SkyCD catalog.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **CdCat Hyper Catalog**, and install it. Restart SkyCD, then open the source file in SkyCD.

## Supported formats

- [Hyper's CD Catalog and its HCF format](https://cdcat.sourceforge.net/web/uk/index_noframe.html)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.CDCat.Tests/SkyCD.Plugin.FileFormat.CDCat.Tests.csproj -c Release

## License

[MIT](LICENSE). See the [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) for the extracted code.
