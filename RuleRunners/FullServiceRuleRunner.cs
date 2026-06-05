using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class FullServiceRuleRunner(Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var heicRule = new ConvertHeicRule(input, log);
        heicRule.Run();

        var dateNameRule = new DateNameRule(input, log);
        dateNameRule.Run();

        var categorizeIntoMonthsRule = new CategorizeIntoMonthsRule(input, log);
        categorizeIntoMonthsRule.Run();
    }
}
