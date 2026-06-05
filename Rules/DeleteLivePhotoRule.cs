using Starchive.Logging;

namespace Starchive.Rules;

public class DeleteLivePhotoRule : BaseStarchiveRule, IStarchiveRule
{
    private Input input;
    private Logger log;

    public DeleteLivePhotoRule(Input input, Logger log) : base(input)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        var files = this.GetMediaFiles();

        // Group files by name (without extension)
        var groupedByName = files
            .GroupBy(f => Path.GetFileNameWithoutExtension(f.Name))
            .ToList();

        var videoExtensions = new[] { ".mov", ".mp4", ".m4v" };
        var imageExtensions = new[] { ".jpg", ".jpeg", ".heic" };
        const long maxVideoSizeBytes = 5 * 1024 * 1024; // 5 MB

        foreach (var group in groupedByName)
        {
            var videoFile = group.FirstOrDefault(f => videoExtensions.Contains(f.Extension.ToLower()));
            var imageFile = group.FirstOrDefault(f => imageExtensions.Contains(f.Extension.ToLower()));

            if (videoFile != null && imageFile != null && videoFile.Length <= maxVideoSizeBytes)
            {
                log.Info($"Deleting live photo video: {videoFile.Name}");
                if (this.input.MakeChanges)
                {
                    File.Delete(videoFile.FullName);
                }
            }
        }
    }

}
