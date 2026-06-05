namespace Starchive;

public class Input
{
    public Input() { }
    public Input(string[] args)
    {
        this.parseArgs(args);
    }

    /// <summary>
    /// Program Action - what known operations should run
    /// </summary>
    public ProgramAction ProgramAction { get; set; }

    /// <summary>
    /// Directory that this program will operate on
    /// </summary>
    public string Dir { get; set; } = Directory.GetCurrentDirectory();

    /// <summary>
    /// Confirm to actually change files in the file system
    /// Otherwise, just make CLI comments as if things are changing
    /// </summary>
    public bool MakeChanges { get; set; } = true;


    private void parseArgs(string[] args)
    {
        foreach (string arg in args)
        {
            if (arg.ToLower().Equals("starchive"))
            {
                // as in "dotnet run Starchive"
                continue;
            }

            // Try to see if this arg could be a ProgramAction
            if (this.ProgramAction == default(ProgramAction))
            {
                string maybeProgramAction = arg.ToLower();

                ProgramAction newAction;
                newAction = maybeProgramAction switch
                {
                    "-h" or "--help" or "help" => ProgramAction.Help,
                    "video" or "videoconversion" => ProgramAction.VideoConversion,
                    "heic" or "heck" or "format" => ProgramAction.Heic,
                    "datename" or "datenames" or "rename" or "namedate" => ProgramAction.DateName,
                    "categorize" or "cats" or "datefolders" or "months" => ProgramAction.YearMonthFolder,
                    "yearfolder" or "yearfolders" or "years" => ProgramAction.YearFolder,
                    "livephoto" or "live" => ProgramAction.LivePhoto,
                    "duplicates" or "dupes" => ProgramAction.Duplicates,
                    "full" or "all" => ProgramAction.FullService,
                    _ => ProgramAction.Info
                };
                if (newAction != ProgramAction.Info)
                {
                    this.ProgramAction = newAction;
                    continue;
                } // Otherwise this is something else
            }

            // Set the directory, if given, including relative paths
            if (Directory.Exists(arg))
            {
                this.Dir = Path.GetFullPath(arg);
                continue;
            }

            // Test mode (write log but don't change any files)
            if (arg.ToLower() == "-test")
            {
                this.MakeChanges = false;
                continue;
            }

            Console.WriteLine($"Unknown argument: \"{arg}\"");
        }
    }


    public override string ToString()
    {
        return $@"
-= Program Input =-
   ProgramAction:    {this.ProgramAction}
   Dir:              {this.Dir}
   MakeChanges:      {this.MakeChanges}
";
    }
}
