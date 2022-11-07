using ImageMagick;
using Starchive.Logging;

namespace Starchive.Rules;

public class ConvertHeicRule : BaseStarchiveRule, IStarchiveRule
{
    Input input;
    private Logger log;

    public ConvertHeicRule(Input input, Logger log) : base(input)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        log.Debug("Started converting HEIC files");

        var files = this.GetMediaFiles(".heic");
        foreach (var file in files)
        {
            ConvertHeic(file.FullName);
        }

        log.Debug("Finished converting HEIC files");
    }

    private void ConvertHeic(string file)
    {
        // Fix the filename
        string convertedFilename = file.Replace(".heic", ".jpg", true, System.Globalization.CultureInfo.CurrentCulture);

        log.Trace($"Converting {file} to {convertedFilename}!");

        if (this.input.MakeChanges)
        {
            // Convert it from HEIC to JPEG
            using (var image = new MagickImage(file))
            {
                image.Quality = 80;
                image.Write(convertedFilename);
            }

            CopyPropertiesToNewFile(file, convertedFilename);

            // Delete the old HEIC file
            File.Delete(file);
        }
    }
}
