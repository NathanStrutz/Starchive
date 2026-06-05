using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class YearMonthFolderRuleRunner (Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var categorizeIntoMonthsRule = new CategorizeIntoMonthsRule(input, log);
        categorizeIntoMonthsRule.Run();
    }
}
