namespace Starchive;

internal class Program
{
    static void Main(string[] args)
    {
        var log = new Starchive.Logging.Logger();

        // literally no terminals will render emojis
        log.Info("""

            ------ 🌟⭐ STARCHIVE ⭐🌟 ------
            """);
        var input = new Input(args);

        log.Debug(input.ToString());

        switch (input.ProgramAction)
        {
            case ProgramAction.Info:
                new Help().DisplayInfo();
                break;
            case ProgramAction.Help:
                new Help().DisplayHelp();
                break;

            default:
                new StarchiveApplication(input, log).Run();
                break;
        }
        log.Info("""

            ------ ⭐🌟 STARCHIVE OUT 🌟⭐ ------
            """);

    }

}
