using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class DateNameRuleRunner : IRuleRunner
{
    Logger log;
    public DateNameRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        var dateNameRule = new DateNameRule(input, log);
        dateNameRule.Run();
    }
}
