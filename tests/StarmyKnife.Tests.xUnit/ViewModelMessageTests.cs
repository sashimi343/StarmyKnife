using System.Windows;

using Moq;

using StarmyKnife.Contracts.Services;
using StarmyKnife.Core.Contracts.Services;
using StarmyKnife.Models;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.Tests.xUnit.Helpers;
using StarmyKnife.ViewModels;

using Unity;

using Xunit;

namespace StarmyKnife.Tests.XUnit;

public class ViewModelMessageTests
{
    private readonly IUnityContainer _container = TestUtility.GetConfiguredUnityContainer();
    private readonly Mock<IMessageService> _messages = new();

    public ViewModelMessageTests()
    {
        _container.RegisterInstance(_messages.Object);
    }

    [Fact]
    public void Generator_PluginThrows_ShowsMessageAndClearsOutput()
    {
        _container.Resolve<IPluginLoaderService>().LoadPlugins(typeof(ThrowingGenerator).Assembly);
        var vm = _container.Resolve<GeneratorViewModel>();
        vm.SelectedPlugin = vm.AvailablePlugins.Single(p => p.Plugin is ThrowingGenerator);
        vm.Output = "previous";

        vm.GenerateCommand.Execute();

        Assert.Equal("", vm.Output);
        _messages.Verify(m => m.Show(It.Is<string>(s => s.Contains(ThrowingGenerator.ErrorMessage)), "", MessageBoxImage.None), Times.Once);
        _messages.VerifyNoOtherCalls();
    }

    [Fact]
    public void ListConverter_InvalidItem_ShowsMessageAndConvertsRest()
    {
        var vm = CreateBase64ListConverter("YQ==", "!", "Yg==");

        vm.ConvertAllCommand.Execute();

        Assert.Equal(["a", "", "b"], vm.Items.Select(i => i.Output));
        _messages.Verify(m => m.Show(It.Is<string>(s => s.Contains("2-th input")), "Conversion Error", MessageBoxImage.Warning), Times.Once);
        _messages.VerifyNoOtherCalls();
    }

    [Fact]
    public void ListConverter_TooManyErrors_StopsConversion()
    {
        var vm = CreateBase64ListConverter("!", "!", "!", "!", "YQ==");

        vm.ConvertAllCommand.Execute();

        Assert.Equal("", vm.Items[4].Output);
        _messages.Verify(m => m.Show(It.Is<string>(s => s.StartsWith("Error while converting")), "Conversion Error", MessageBoxImage.Warning), Times.Exactly(4));
        _messages.Verify(m => m.Show(It.Is<string>(s => s.StartsWith("Too many errors")), "Conversion Error", MessageBoxImage.Warning), Times.Once);
        _messages.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("<root>", "/root")] // invalid XML
    [InlineData("<root />", "///")] // invalid XPath
    public void XPathFinder_InvalidInput_ShowsWarningAndClearsResults(string xml, string xpath)
    {
        var vm = _container.Resolve<XPathFinderViewModel>();
        vm.SearchResults.Add("previous");
        vm.InputXml = xml;
        vm.SelectedXPath = xpath;

        vm.SearchCommand.Execute();

        Assert.Empty(vm.SearchResults);
        _messages.Verify(m => m.Show(It.IsAny<string>(), "Error", MessageBoxImage.Warning), Times.Once);
        _messages.VerifyNoOtherCalls();
    }

    [Fact]
    public void XPathFinder_ValidInput_ShowsNoMessage()
    {
        var vm = _container.Resolve<XPathFinderViewModel>();
        vm.InputXml = "<root><a>1</a></root>";
        vm.SelectedXPath = "/root/a";

        vm.SearchCommand.Execute();

        Assert.Equal(["<a>1</a>"], vm.SearchResults);
        _messages.VerifyNoOtherCalls();
    }

    private ListConverterViewModel CreateBase64ListConverter(params string[] inputs)
    {
        var vm = _container.Resolve<ListConverterViewModel>();
        vm.SelectedPlugin = vm.AvailablePlugins.Single(p => p.Name == "From Base64");
        vm.AddPluginCommand.Execute();
        foreach (var input in inputs)
        {
            vm.Items.Add(new ListConverterItem(input));
        }
        return vm;
    }
}

[StarmyKnifePlugin("Throwing generator")]
public class ThrowingGenerator : PluginBase, IGenerator
{
    public const string ErrorMessage = "generator failed";

    public string Generate(PluginParameterCollection parameters) => throw new InvalidOperationException(ErrorMessage);

    protected override void ConfigureParameters(PluginParametersConfiguration configuration)
    {
    }
}
