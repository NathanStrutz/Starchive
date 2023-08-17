using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class DateCategorizationRuleRunner : IRuleRunner
{
    Logger log;
    public DateCategorizationRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        var dateCategorizationRule = new CategorizeByDateRule(input, log);
        dateCategorizationRule.Run();
    }
}
