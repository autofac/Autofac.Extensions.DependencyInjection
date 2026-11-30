// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extensions.DependencyInjection.Test;

public sealed class AutofacChildLifetimeScopeServiceProviderFactoryTestsSplit
{
    private static ILifetimeScope GetRootLifetimeScope() => new ContainerBuilder().Build();

    [Fact]
    public void CreateServiceProviderThrowsWhenProvidedNullAdapter()
    {
        var factory = new AutofacChildLifetimeScopeServiceProviderFactory(GetRootLifetimeScope);

        var exception = Assert.Throws<ArgumentNullException>(() => factory.CreateServiceProvider(null!));

        Assert.Equal("containerBuilder", exception.ParamName);
    }

    [Fact]
    public void Ctor_NullRootAccessor()
    {
        Assert.Throws<ArgumentNullException>(() => new AutofacChildLifetimeScopeServiceProviderFactory((Func<ILifetimeScope>)null!));
    }

    [Fact]
    public void Ctor_NullRootScope()
    {
        Assert.Throws<ArgumentNullException>(() => new AutofacChildLifetimeScopeServiceProviderFactory((ILifetimeScope)null!));
    }
}
