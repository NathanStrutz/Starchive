using Starchive.Logging;
using Starchive.RuleRunners;

namespace Starchive;

internal class StarchiveApplication
{
    private Input input;
    private Logger log;

    internal StarchiveApplication(Input input, Logger log)
    {
        this.input = input;
        this.log = log;
    }

    public void Run()
    {
        log.Trace($"Running with {input.ProgramAction} rules");
        IRuleRunner ruleRunner = input.ProgramAction switch
        {
            // ProgramAction.FullService => new FullServiceRuleRunner(log),
            ProgramAction.DateName => new DateNameRuleRunner(log),
            ProgramAction.Heic => new ConvertHeicRuleRunner(log),
            ProgramAction.VideoConversion => new VideoConversionRuleRunner(log),
            ProgramAction.YearMonthFolder => new YearMonthFolderRuleRunner(log),
            ProgramAction.YearFolder => new YearFolderRuleRunner(log),
            ProgramAction.LivePhoto => new LivePhotoRuleRunner(log),
            ProgramAction.Duplicates => new DuplicatesRuleRunner(log),
            _ => throw new Exception("Program action unknown")
        };

        ruleRunner.Run(input);
    }
}
