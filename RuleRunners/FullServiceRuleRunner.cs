using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class FullServiceRuleRunner : IRuleRunner
{
    Logger log;
    public FullServiceRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        var heicRule = new ConvertHeicRule(input, log);
        heicRule.Run();

        var dateNameRule = new DateNameRule(input, log);
        dateNameRule.Run();

        var categorizeByDateRule = new CategorizeByDateRule(input, log);
        categorizeByDateRule.Run();
    }
}
