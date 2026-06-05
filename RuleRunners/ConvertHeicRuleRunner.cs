using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class ConvertHeicRuleRunner(Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var convertHeicRule = new ConvertHeicRule(input, log);
        convertHeicRule.Run();
    }
}
