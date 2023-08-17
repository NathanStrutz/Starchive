using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class VideoConversionRuleRunner : IRuleRunner
{
    Logger log;
    public VideoConversionRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        throw new NotImplementedException();
    }
}
