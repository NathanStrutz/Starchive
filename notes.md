# Starchive

(these are my personal notes, just for my own notekeeping)

## Strutz Photo Archive Utilities

### Application Features

-   [ ] Appliation basics

    -   [ ] Help screen
    -   [ ] Determine input request

-   [ ] Distribute into Year/Month subfolders
-   [ ] Convert HEIC files to JPEG
-   [ ] Look for duplicate images and videos (by file name & date)
    -   [ ] Remove inferior files (HEIC, MOV, or by date & size)
    -   [ ] Remove Live Photos
    -   [ ] Transfer file dates
        -   [ ] Based on oldest sibling file dates
        -   [ ] Based on file name

### Legacy Features

These feature exist as Node.js scripts, and should be converted:

-   categorize-by-date.js
    -   Move files into folders based on the dates they were taken
    -   Uses file dates and file names (if dated) to sort
    -   Output folders are `yyyy/mm mmmm`, e.g. `2022/04 April`
-   delete-downgrade-videos.js
    -   Remove inferior video files
    -   Compare video files with the same name & different extensions
-   dump-live-photos.js
    -   Delete .mov files with the same name as their heic/jpg counterparts
-   family-photo-utils.js
    -   Utilities library
        -   getBaseFilename() - string util, "IMG_0123.jpg" to "IMG_0123", needed frequently
        -   getFileStats() - create a keyed collection of cached file properties
-   magick-heic-converter.js
    -   Convert HEIC images to JPEG
    -   Uses ImageMagick since it's the only tool that can read HEIC
    -   80% JPEG compression is roughly the same file size, and looks identical
-   transfer-dates.js
    -   Copy file attribute dates from similarly-named files
    -   Selects the oldest file to copy attributes into the newest files
    -   Required for videos, not required for images because ImageMagick does this naturally

### Date Copying

I already wrote a .NET CLI tool to copy created/modified/etc. dates from an old file to a new one:

-   `D:\Utils\Copydater`

### ImageMagick

Convert HEIC files to JPEG with ImageMagick. Other methods seem to create worse versions of files, and ImageMagick is perfect for CLI applications.

-   https://github.com/dlemstra/Magick.NET

### Handbrake

Convert video files to improve compression with the Handbrake Wrapper

-   https://github.com/rosenbjerg/HandbrakeCliWrapper-NetStandard
