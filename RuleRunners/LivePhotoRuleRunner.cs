using Starchive.Logging;
using Starchive.Rules;

namespace Starchive.RuleRunners;

internal class LivePhotoRuleRunner(Logger log) : IRuleRunner
{
    public void Run(Input input)
    {
        var deleteLivePhotoRule = new DeleteLivePhotoRule(input, log);
        deleteLivePhotoRule.Run();
    }
}
