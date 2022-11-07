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
        var argList = new List<string>(args);

        while (argList.Count > 0)
        {
            string arg = argList.First();

            if (arg.ToLower().Equals("starchive"))
            {
                // as in "dotnet run Starchive"
                argList.RemoveAt(0);
                continue;
            }

            string maybeProgramAction = arg.ToLower();
            if (Enum.IsDefined(typeof(ProgramAction), arg))
            {
                this.ProgramAction = ProgramAction.Help;
                argList.RemoveAt(0);
                continue;
            }
            else if (maybeProgramAction == "help" || maybeProgramAction == "-h" || maybeProgramAction == "--help")
            {
                ProgramAction = ProgramAction.Help;
                argList.RemoveAt(0);
                continue;
            }
            else if (maybeProgramAction == "videoconversion" || maybeProgramAction == "video")
            {
                ProgramAction = ProgramAction.VideoConversion;
                argList.RemoveAt(0);
                continue;
            }
            else if (maybeProgramAction == "default" || maybeProgramAction == "normal")
            {
                ProgramAction = ProgramAction.Default;
                argList.RemoveAt(0);
                continue;
            }

            if (Directory.Exists(arg))
            {
                this.Dir = Path.GetFullPath(arg);
                argList.RemoveAt(0);
                continue;
            }

            Console.WriteLine($"Unknown argument: \"{arg}\"");
            argList.RemoveAt(0);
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

