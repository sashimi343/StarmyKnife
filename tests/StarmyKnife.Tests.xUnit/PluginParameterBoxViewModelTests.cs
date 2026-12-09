using StarmyKnife.Core.Contracts.Services;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.Tests.xUnit.Helpers;
using StarmyKnife.UserControls.ViewModels;

using Unity;

using Xunit;

namespace StarmyKnife.Tests.XUnit;

public class PluginParameterBoxViewModelTests
{
    [Fact]
    public void ParameterChange_NotifiesOnlyOwningBoxOnce()
    {
        var loader = TestUtility.GetConfiguredUnityContainer().Resolve<IPluginLoaderService>();
        var plugin = loader.GetPlugins<IConverter>(out _)
            .First(p => p.Name.StartsWith("Replace text"));

        var boxA = new PluginParameterBoxViewModel(plugin);
        var boxB = new PluginParameterBoxViewModel(plugin);
        var countA = 0;
        var countB = 0;
        boxA.Changed += (_, _) => countA++;
        boxB.Changed += (_, _) => countB++;

        var textParam = boxA.ParametersViewModels.OfType<TextPluginParameterViewModel>().First();
        textParam.Text = "changed";

        Assert.Equal(1, countA);
        Assert.Equal(0, countB);
    }
}
