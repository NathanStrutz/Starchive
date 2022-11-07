namespace Starchive;

internal class Help
{
    internal void Display()
    {
        Console.WriteLine(@"
-= Displaying Help Content =-

   Command-line switches
   help, -h, --help          This help content
   default, normal           Default behavior
   video, VideoConversion    Default + convert some video files

   Default Behavior:
    - Convert HEIC files to JPEG
    - Distribute into Year/Month subfolders
    - Look for duplicate files (by file name & date)
      - Remove Live Photos
      - Transfer file dates from old to new files
      - Remove inferior files

");
    }
}
