using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class DateNameRuleRunner(Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var dateNameRule = new DateNameRule(input, log);
        dateNameRule.Run();
    }
}
