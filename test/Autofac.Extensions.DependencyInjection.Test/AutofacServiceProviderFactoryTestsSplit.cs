// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extensions.DependencyInjection.Test;

public class AutofacServiceProviderFactoryTestsSplit
{
    [Fact]
    public void CreateServiceProviderThrowsWhenProvidedNullContainerBuilder()
    {
        var factory = new AutofacServiceProviderFactory();

        var exception = Assert.Throws<ArgumentNullException>(() => factory.CreateServiceProvider(null!));

        Assert.Equal("containerBuilder", exception.ParamName);
    }
}
