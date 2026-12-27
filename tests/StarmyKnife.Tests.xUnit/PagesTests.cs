using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.IO;
using System.Reflection;
using System.Text;

using Microsoft.Extensions.Configuration;

using Moq;

using Prism.Regions;

using StarmyKnife.Contracts.Services;
using StarmyKnife.Core.Contracts.Services;
using StarmyKnife.Core.Plugins;
using StarmyKnife.Core.Services;
using StarmyKnife.Models;
using StarmyKnife.Services;
using StarmyKnife.Tests.xUnit.Helpers;
using StarmyKnife.ViewModels;

using Unity;
using Unity.Injection;

using Xunit;

namespace StarmyKnife.Tests.XUnit;

public class PagesTests
{
    private readonly IUnityContainer _container;

    public PagesTests()
    {
        _container = TestUtility.GetConfiguredUnityContainer();
    }

    // TODO: Add tests for functionality you add to ChainConverterViewModel.
    [Fact]
    public void TestChainConverterViewModelCreation()
    {
        var vm = _container.Resolve<ChainConverterViewModel>();
        Assert.NotNull(vm);
    }

    // TODO: Add tests for functionality you add to GeneratorViewModel.
    [Fact]
    public void TestGeneratorViewModelCreation()
    {
        var vm = _container.Resolve<GeneratorViewModel>();
        Assert.NotNull(vm);
    }

    // TODO: Add tests for functionality you add to PrettyValidatorViewModel.
    [Fact]
    public void TestPrettyValidatorViewModelCreation()
    {
        var vm = _container.Resolve<PrettyValidatorViewModel>();
        Assert.NotNull(vm);
    }

    // TODO: Add tests for functionality you add to SettingsViewModel.
    [Fact]
    public void TestSettingsViewModelCreation()
    {
        var vm = _container.Resolve<SettingsViewModel>();
        Assert.NotNull(vm);
    }

    [Fact]
    public void ChainConverter_ErrorMessage_NamesFailedConverterAndIsClearedOnSuccess()
    {
        var vm = _container.Resolve<ChainConverterViewModel>();
        vm.SelectedPlugin = vm.AvailablePlugins.Single(p => p.Name == "From Base64");
        vm.AddPluginCommand.Execute();

        vm.Input = "!";
        vm.ConvertCommand.Execute();
        Assert.StartsWith("From Base64: ", vm.ErrorMessage);

        vm.Input = "YQ==";
        vm.ConvertCommand.Execute();
        Assert.Null(vm.ErrorMessage);
        Assert.Equal("a", vm.Output);
    }

    [Fact]
    public void Generator_InvalidCount_IsKeptAndDisablesGenerate()
    {
        var vm = _container.Resolve<GeneratorViewModel>();

        vm.NumberOfGeneration = 0;
        Assert.Equal(0, vm.NumberOfGeneration);
        Assert.False(vm.GenerateCommand.CanExecute());

        vm.NumberOfGeneration = 2;
        Assert.True(vm.GenerateCommand.CanExecute());
    }
}
