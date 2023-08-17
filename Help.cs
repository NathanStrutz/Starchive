namespace Starchive;

internal class Help
{
    internal void DisplayInfo()
    {
        Console.WriteLine(@"
 Command-line switches
   -h, --help            Help content
   -test                 Test mode, won't change files, output logged
  Primary Controls:
   datename, rename      Prefix image filenames with the dates taken
   categorize, cats,
   datefolder            Move files into year/month locations
   heic, heck, format    Convert stupid HEIC images to jpeg
   video                 Convert some video files
   full                  Do everything!

");
    }
    internal void DisplayHelp()
    {
        Console.WriteLine(@"
-= Displaying Help Content =-

 Command-line switches
   -h, --help            This help content
   -test                 Test mode, won't change files, output logged
  Primary Controls:
   datename, rename      Prefix image filenames with the dates taken
   categorize, cats,
   datefolder            Move files into year/month locations
   heic, heck, format    Convert stupid HEIC images to jpeg
   video                 Convert some video files
   full                  Do everything!
    - Convert HEIC files to JPEG
    - Distribute into Year/Month subfolders
    - Look for duplicate files (by file name & date)
      - Remove Live Photos
      - Transfer file dates from old to new files
      - Remove inferior files

");
    }
}
