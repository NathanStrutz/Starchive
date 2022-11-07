namespace Starchive;

internal class Program
{
    static void Main(string[] args)
    {
        var log = new Starchive.Logging.Logger();

        log.Info("------ 🌟⭐ STARCHIVE ⭐🌟 ------");
        var input = new Input(args);

        log.Debug(input.ToString());

        switch (input.ProgramAction)
        {
            case ProgramAction.Help:
                new Help().Display();
                break;

            case ProgramAction.VideoConversion:
                new StarchiveApplication(input, log).Run();
                break;

            default:
                new StarchiveApplication(input, log).Run();
                break;
        }
        log.Info("------ ⭐🌟 STARCHIVE OUT 🌟⭐ ------");

    }

}
