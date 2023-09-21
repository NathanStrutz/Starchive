using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;

namespace Starchive.Rules;

public abstract class BaseStarchiveRule
{
    private Input input;
    public BaseStarchiveRule(Input input)
    {
        this.input = input;
    }

    protected Regex fileDatePattern = new Regex("^(?<year>20\\d\\d)(?<month>[01]\\d)(?<day>[0123]\\d)[_-]");
    protected Regex fileDateTimePattern = new Regex("^(?<year>20\\d\\d)(?<month>[01]\\d)(?<day>[0123]\\d)_(?<hour>\\d\\d)(?<minute>\\d\\d)(?<second>\\d\\d)");


    /// <summary>
    /// Get all the files of known media types
    /// </summary>
    protected IEnumerable<FileInfo> GetMediaFiles()
    {
        var extensions = new List<string> {
            ".jpg",".jpeg",".heic",".png",".bmp",".gif",".arw",".psd",
            ".avi",".mov",".mpg",".mpeg",".mp4",".m4v",".wmv"
        };
        return GetMediaFiles(extensions);
    }

    /// <summary>
    /// Get all the files of the given media type
    /// </summary>
    /// <param name="extension">lowercase string file extension with leading dot</param>
    protected IEnumerable<FileInfo> GetMediaFiles(string extension)
    {
        var extensions = new List<string> { extension };
        return GetMediaFiles(extensions);
    }

    /// <summary>
    /// Get all the files of the given media types
    /// </summary>
    /// <param name="extension1">lowercase string file extension with leading dot</param>
    /// <param name="extension2">lowercase string file extension with leading dot</param>
    protected IEnumerable<FileInfo> GetMediaFiles(string extension1, string extension2)
    {
        var extensions = new List<string> { extension1, extension2 };
        return GetMediaFiles(extensions);
    }

    /// <summary>
    /// Get all the files of the given media types
    /// </summary>
    /// <param name="extensions">List of lowercase file extensions with leading dots</param>
    protected IEnumerable<FileInfo> GetMediaFiles(IEnumerable<string> extensions)
    {
        var dirInfo = new DirectoryInfo(input.Dir);
        var files = dirInfo.GetFiles().AsEnumerable();
        files = files.Where(file => extensions.Contains(file.Extension.ToLower()));
        return files;
    }

    /// <summary>
    /// Parses DateTime info from the file's name
    /// </summary>
    /// <param name="file">FileInfo whose name matches `fileDateTimePattern` or `fileDatePattern`</param>
    /// <returns>The DateTime from the file, assuming the camera had it correct</returns>
    protected DateTime GetFileDateFromFileName(FileInfo file)
    {
        var fileDateParts = fileDateTimePattern.Match(file.Name);
        if (fileDateParts.Success)
        {
            return new DateTime(
                Int32.Parse(fileDateParts.Groups["year"].Value),
                Int32.Parse(fileDateParts.Groups["month"].Value),
                Int32.Parse(fileDateParts.Groups["day"].Value),
                Int32.Parse(fileDateParts.Groups["hour"].Value),
                Int32.Parse(fileDateParts.Groups["minute"].Value),
                Int32.Parse(fileDateParts.Groups["second"].Value)
            );
        }

        fileDateParts = fileDatePattern.Match(file.Name);
        if (fileDateParts.Success)
        {
            return new DateTime(
                Int32.Parse(fileDateParts.Groups["year"].Value),
                Int32.Parse(fileDateParts.Groups["month"].Value),
                Int32.Parse(fileDateParts.Groups["day"].Value)
            );
        }

        return DateTime.MinValue;
    }

    /// <summary>
    /// Get file date from image EXIF data (metadata from the camera)
    /// </summary>
    /// <param name="file"></param>
    /// <returns>The file date, if found</returns>
    /// <exception cref="System.ArgumentException">No such attribute</exception>
    protected DateTime GetFileDateFromExif(FileInfo file)
    {
        try
        {
            using (FileStream fs = new FileStream(file.FullName, FileMode.Open, FileAccess.Read))
            {
                using (Image myImage = Image.FromStream(fs, false, false))
                {
                    Regex r = new Regex(":");
                    PropertyItem? propItem = myImage.GetPropertyItem(36867);
                    string dateTaken = r.Replace(Encoding.UTF8.GetString(propItem.Value), "-", 2);
                    return DateTime.Parse(dateTaken);
                }
            }
        }
        catch
        {
            return DateTime.MinValue;
        }
    }

    /// <summary>
    /// Get a file's oldest date based on the file's own attributes
    /// </summary>
    /// <param name="file"></param>
    /// <returns>File creation or last viewed/modified DateTime, whichever is older</returns>
    protected DateTime GetFileDateFromAttributes(FileInfo file)
    {
        var dates = new List<DateTime>{
            File.GetCreationTime(file.FullName),
            File.GetLastWriteTime(file.FullName),
            File.GetLastAccessTime(file.FullName)
        };
        return dates.Aggregate(dates[0], (prev, curr) => prev > curr ? curr : prev);
    }

    /// <summary>
    /// Copy file properties from the old file to the new one.
    /// This is needed to keep the same creation date so that the file will be categorized by the correct date.
    /// </summary>
    public void CopyPropertiesToNewFile(FileInfo oldFile, FileInfo newFile)
    {
        newFile.CreationTime = oldFile.CreationTime;
        newFile.LastWriteTime = oldFile.LastWriteTime;
        newFile.LastAccessTime = oldFile.LastAccessTime;
    }
    public void CopyPropertiesToNewFile(string oldFile, string newFile)
    {
        this.CopyPropertiesToNewFile(new FileInfo(oldFile), new FileInfo(newFile));
    }

}
