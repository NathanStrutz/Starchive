using Starchive.Logging;

namespace Starchive.Rules;

public class CategorizeIntoYearsRule : BaseStarchiveRule, IStarchiveRule
{
    private Input input;
    private Logger log;

    public CategorizeIntoYearsRule(Input input, Logger log) : base(input)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        var files = this.GetMediaFiles();
        foreach (var file in files)
        {
            DateTime dateCreated;
            if (fileDateTimePattern.IsMatch(file.Name))
            {
                log.Trace($"Categorizing {file.Name} by the date in its filename");
                dateCreated = GetFileDateFromFileName(file);
            }
            else
            {
                try
                {
                    dateCreated = GetFileDateFromExif(file);
                    log.Trace($"It looks like {file.Name} had valid EXIF data!");
                }
                catch
                {
                    log.Trace($"Could not read EXIF data for {file.Name}. Trying file attributes");
                    dateCreated = GetFileDateFromAttributes(file);
                }
            }

            if (dateCreated.Equals(DateTime.MinValue))
            {
                log.Debug($"Could not determine {file.Name}'s file date. Something went wrong I guess.");
            }
            else
            {
                log.Debug($"{file.Name} goes to {dateCreated.Year}/");
            }

            if (this.input.MakeChanges)
            {
                var slash = Path.DirectorySeparatorChar;
                var targetFolder = $"{this.input.Dir}{slash}{dateCreated.Year}{slash}";
                Directory.CreateDirectory(targetFolder);
                file.MoveTo($"{targetFolder}{file.Name}");
            }
        }
    }

}
