using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;
using Starchive.Logging;

namespace Starchive.Rules;

public class CategorizeByDateRule : BaseStarchiveRule, IStarchiveRule
{
    private Input input;
    private Logger log;

    public CategorizeByDateRule(Input input, Logger log) : base(input)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        var dirInfo = new DirectoryInfo(this.input.Dir);
        var files = dirInfo.GetFiles();
        foreach (var file in files)
        {
            DateTime dateCreated;
            if (fileDatePattern.IsMatch(file.Name))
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
                log.Debug($"{file.Name} goes to {dateCreated.Year}/{dateCreated.Month.ToString("00")} {dateCreated.ToString("MMMM")}/");
            }

            if (this.input.MakeChanges)
            {
                var slash = Path.DirectorySeparatorChar;
                var month = $"{dateCreated.Month.ToString("00")} {dateCreated.ToString("MMMM")}";
                var targetFolder = $"{this.input.Dir}{slash}{dateCreated.Year}{slash}{month}{slash}";
                Directory.CreateDirectory(targetFolder);
                file.MoveTo($"{targetFolder}{file.Name}");
            }
        }
    }

}
