using ImageMagick;
using Starchive.Logging;

namespace Starchive.Rules;

public class DateNameRule : BaseStarchiveRule, IStarchiveRule
{
    Input input;
    private Logger log;

    public DateNameRule(Input input, Logger log) : base(input)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        log.Debug("Started naming files with their dates");

        var files = this.GetMediaFiles(".jpg", ".jpeg");
        foreach (var file in files)
        {
            if (!FilenameAlreadyHasDate(file))
            {
                RenameFileWithDate(file);
            }
        }

        log.Debug("Finished naming files with their dates");
    }

    private bool FilenameAlreadyHasDate(FileInfo file)
    {
        return !GetFileDateFromFileName(file).Equals(DateTime.MinValue);
    }

    private void RenameFileWithDate(FileInfo file)
    {

        DateTime newFileDate = GetFileDateFromExif(file);
        if (newFileDate == DateTime.MinValue)
        {
            log.Debug($"Looking for datetime data from attribues: {file.Name}.");
            newFileDate = GetFileDateFromAttributes(file);
        }
        else
        {
            log.Debug($"Found datetime info from {file.Name} EXIF data.");
        }

        // Fix the filename
        string renamedFilename = newFileDate.ToString("yyyyMMdd") + "-" + file.Name;

        log.Trace($"Renaming {file.FullName} to {renamedFilename}!");

        if (this.input.MakeChanges)
        {
            file.MoveTo(renamedFilename);
        }
    }
}
