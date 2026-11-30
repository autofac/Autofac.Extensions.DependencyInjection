// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Extensions.DependencyInjection.Specification.Test;

public class ServiceProviderFactoryTests
{
    [Fact]
    public void CanProvideContainerBuildOptionsAndConfigurationAction()
    {
        var factory = new AutofacServiceProviderFactory(
            ContainerBuildOptions.ExcludeDefaultModules,
            config => config.Register(c => "Foo"));
        var builder = factory.CreateBuilder(new ServiceCollection());

        var serviceProvider = factory.CreateServiceProvider(builder);

        Assert.NotNull(serviceProvider.GetService<string>());
        Assert.Null(serviceProvider.GetService<Lazy<string>>());
    }

    [Fact]
    public void CreateBuilderAllowsNullConfigurationAction()
    {
        var factory = new AutofacServiceProviderFactory(null);

        var builder = factory.CreateBuilder(new ServiceCollection());

        Assert.NotNull(builder);
    }

    [Fact]
    public void CreateBuilderAppliesConfigurationAction()
    {
        var factory = new AutofacServiceProviderFactory(config => config.Register(c => "Foo"));

        var builder = factory.CreateBuilder(new ServiceCollection());

        Assert.Equal("Foo", builder.Build().Resolve<string>());
    }

    [Fact]
    public void CreateBuilderPopulatesServices()
    {
        var factory = new AutofacServiceProviderFactory();
        var services = new ServiceCollection();
        services.AddTransient<object>();

        var builder = factory.CreateBuilder(services);

        Assert.True(builder.Build().IsRegistered<object>());
    }

    [Fact]
    public void CreateBuilderReturnsContainerBuilder()
    {
        var factory = new AutofacServiceProviderFactory();

        var builder = factory.CreateBuilder(new ServiceCollection());

        Assert.NotNull(builder);
    }

    [Fact]
    public void CreateServiceProviderResolvesPopulatedServices()
    {
        var factory = new AutofacServiceProviderFactory();
        var services = new ServiceCollection().AddTransient<object>();
        var builder = factory.CreateBuilder(services);

        var serviceProvider = factory.CreateServiceProvider(builder);

        Assert.NotNull(serviceProvider.GetService(typeof(object)));
    }

    [Fact]
    public void CreateServiceProviderReturnsAutofacServiceProvider()
    {
        var factory = new AutofacServiceProviderFactory();

        var serviceProvider = factory.CreateServiceProvider(new ContainerBuilder());

        Assert.IsType<AutofacServiceProvider>(serviceProvider);
    }

    [Fact]
    public void CreateServiceProviderUsesDefaultContainerBuildOptions()
    {
        var factory = new AutofacServiceProviderFactory();
        var services = new ServiceCollection().AddSingleton("Foo");
        var builder = factory.CreateBuilder(services);

        var serviceProvider = factory.CreateServiceProvider(builder);

        Assert.NotNull(serviceProvider.GetService<Lazy<string>>());
    }

    [Fact]
    public void CreateServiceProviderUsesProvidedContainerBuildOptions()
    {
        var options = ContainerBuildOptions.ExcludeDefaultModules;
        var factory = new AutofacServiceProviderFactory(options);
        var services = new ServiceCollection().AddSingleton("Foo");
        var builder = factory.CreateBuilder(services);

        var serviceProvider = factory.CreateServiceProvider(builder);

        Assert.Null(serviceProvider.GetService<Lazy<string>>());
    }
}
