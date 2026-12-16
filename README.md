[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.CDCat?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.CDCat?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCat/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.CDCat/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCat/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.CDCat/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCat/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# CdCat Hyper Catalog

This plugin lets SkyCD open catalogs made by [Hyper's CD Catalog](https://cdcat.sourceforge.net/web/uk/index_noframe.html),
a media catalog program that keeps one file listing the discs and files you own, saved with the
`.hcf` extension. With it installed, those catalog files appear in SkyCD as an ordinary catalog:
you can browse the discs it recorded, search for entries, and see the details the catalog stored,
such as sizes, dates and notes. Importing is read-only: SkyCD never changes the original file and
cannot save this catalog format back. (The similarly named CDCat command-line CD indexer is a
separate project: [CDCat homepage](https://cdcatalog.sourceforge.net).)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "CdCat Hyper Catalog" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.CDCat.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCat/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, and the size-formatting libraries `SkyCD.Text.Formatting.dll` and
   [Humanizer.dll](https://github.com/Humanizr/Humanizer) it needs) into a new folder under your
   SkyCD plugin folder (set under **Options → Plugins → Plugin folder**). The package carries no
   copy of the SkyCD SDK assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **CdCat Catalog (\*.hcf)** or
**All supported files**, and pick a catalog file, for example `mydiscs.hcf`. SkyCD loads it as a
catalog. The plugin adds no settings page and no window of its own.

## What this plugin supports

Imported from each catalog:

- **Discs**: each recorded disc (a CD, DVD, hard drive, network share or removable drive) becomes a
  top-level entry named after the disc, for example `Greatest Hits CD`. A disc entry carries its
  drive type, the disc number when recorded, the recorded date, and any note or borrower note the
  catalog stored.
- **Folders and files** on those discs, with the names, sizes and dates the catalog recorded. Sizes
  written in readable form, for example `1.5 GB`, are converted to byte counts.
- **Stored details** on Properties (`Alt+Enter`). A file entry carries its note, content
  description and loan details when the catalog had them. Audio entries with stored tags also carry
  `Album`, `Artist`, `Title`, `Year`, `Genre`, `Track`, `Bitrate` and `Duration`. Details written
  inside free-form notes are parsed too: video format and frame rate, audio format and bitrate,
  playback duration, and image or video resolution (`Dimensions`).

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original file is never changed.
- **Newer catalogs**: catalog versions above 2.1 are rejected with a clear error message.
- **Very large catalogs**: an import stops with an error when the catalog's contents grow past
  512 MB.
- **Broken files**: a file with no disc entries, or one that cannot be read, produces an error
  message instead of a half-imported catalog.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCat/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and
  its tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout
  is needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.CDCat/SkyCD.Plugin.FileFormat.CDCat.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.CDCat.Tests/SkyCD.Plugin.FileFormat.CDCat.Tests.csproj -c Release

  The tests write their own synthetic `.hcf` files, so running them needs no Hyper's CD Catalog
  installation.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.