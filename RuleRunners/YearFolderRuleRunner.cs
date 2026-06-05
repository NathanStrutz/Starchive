using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

internal class YearFolderRuleRunner(Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var categorizeIntoYearsRule = new CategorizeIntoYearsRule(input, log);
        categorizeIntoYearsRule.Run();
    }
}
