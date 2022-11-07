using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

public class DefaultRuleRunner : IRuleRunner
{
    Logger log;
    public DefaultRuleRunner(Logger log)
    {
        this.log = log;
    }

    public void Run(Input input)
    {
        var heicRule = new ConvertHeicRule(input, log);
        heicRule.Run();

        var categorizeByDateRule = new CategorizeByDateRule(input, log);
        categorizeByDateRule.Run();
    }
}
