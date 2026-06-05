# Starchive

## Strutz Archive Utilities

I made this utility to help me organize my gigantic library of family photos and videos. I organize them like this:

```text
Family Photos
  ├ 2026
    ├ 11 November
    ├ 12 December
  ├ 2027
    ├ 01 January
    ├ 02 February
```

Occasionally, we empty our phones onto the network, and this tool helps keep our data clean and tidy.

It's not perfect. Starchive will undoubtedly have trouble with certain files, could decide that the EXIF data points to the year 1 AD, or may delete files that you don't intend. Always keep backups before you let a tool like this screw with your computer. It works for me though, and it's been helpful to have a tool do all this organizing.

### Application Features

- [x] Cool inline help screens
- [x] Smart CLI argument inputs
- [x] Safety mode `-test` switch
- [x] Distribute files into Year/ and Year/Month/ subfolders
- [x] Convert HEIC files to JPEG
- [x] Remove Live Photo junk files that I personally dislike
- [ ] Recompress video (Handbrake?)
- [ ] Write exif or fs dates to the file name
- [ ] Write file name dates to exif and fs
- [ ] Look for duplicate images and videos (by file name & date)

### Running it

I wrote it in C#, which seemed like a good idea at the time. I mean, I think it's swell, so here we are, and only about 5% AI assisted. To run it you'll need the .NET SDK. Check the csproj file to confirm what version, but it should be .NET 10. Download, install, then build it with an IDE or CLI.

- `dotnet build` should be enough, but you could do an unnecessary production build with `dotnet publish -c Release`
- The executable gets dropped into `bin/Debug/net10.0/Starchive.exe` (or Release instead of Debug if you did that)
    - You'll need the whole folder because there's a handful of DLLs and a self-powered .NET runtime if you want to have it fully independent and not be forced to install the SDK on every computer
- To run it, you can go to the executable and tell it where your images are, or you can go to your images and tell it where starchive.exe is, or add it to your system path.
    - Come to think of it, this is why we make installers

#### Usage (command prompt).

Most commands have more than one

```txt
$> starchive

$> starchive -h
$> starchive --help
$> starchive help
```

Just run it and you'll see the info content. Search for help and you'll see slightly more details on the help screen.

The output looks something like this:

```txt
------ 🌟⭐ STARCHIVE ⭐🌟 ------

-= Program Input =-
   ProgramAction:    (chosen action, defaults to "Info")
   Dir:              (directory to operate on)
   MakeChanges:      (safety switch boolean)

-= Thing you requested =-

------ ⭐🌟 STARCHIVE OUT 🌟⭐ ------
```

This content will be output and written to a log file. Starchive will always exit without additional prompts. There are no interactive screens or additional inputs to give, it just runs and quits.

```txt
$> starchive datename
$> starchive rename
```

Search through EXIF and file information for the oldest date, then renames the file based on that data. e.g. `DSC03598.jpg` renamed to `20240205-DSC03598.jpg`. The format is `{year(4)}{month(2)}{day(2)}`.

```txt
$> starchive castegorize
$> starchive datefolder
$> starchive months
```
Move files into year/month folders, e.g. `./2026/06 June/`

```txt
$> starchive yearfolder
$> starchive years
```
Move files into year folders, e.g. `./2026/`

```txt
$> starchive heic
$> starchive heck
$> starchive format
```
Convert stupid HEIC files into JPG files. I use this all the time. If the only reason you want my code is to do this, you should just use imagemagick. Nevertheless, Starchive will work well for this job.

```txt
$> starchive livephoto
$> starchive live
```
Get rid of those pesky "live photo" video files (often low-framerate .mov files). It's such a pain, and this saves me days.

There are a couple more promising things like video conversion and the "full" treatment which I haven't completed yet. If you want video conversion and compression, you could use the Handbrake CLI, but if you have to batch it and recompress multiple video files, I'll get to it someday. Maybe sponsor my claude tokens and I'll get it done.

### Legacy Features

Previous JS versions of these tools exist as-is if you want. Check the `js-scripts/` folder.
