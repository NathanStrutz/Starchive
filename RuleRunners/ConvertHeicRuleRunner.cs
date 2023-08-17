using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class ConvertHeicRuleRunner : IRuleRunner
{
    Logger log;
    public ConvertHeicRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        var convertHeicRule = new ConvertHeicRule(input, log);
        convertHeicRule.Run();
    }
}
