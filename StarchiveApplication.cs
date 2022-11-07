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
        IRuleRunner ruleRunner;
        switch (input.ProgramAction)
        {
            case ProgramAction.Default:
                ruleRunner = new DefaultRuleRunner(log);
                break;

            case ProgramAction.VideoConversion:
                throw new NotImplementedException("Video conversion not yet implemented");
                break;

            default:
                throw new Exception();
                break;
        }
        ruleRunner.Run(input);

    }
}
