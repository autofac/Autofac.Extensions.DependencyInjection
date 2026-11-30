// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extensions.DependencyInjection.Test;

public class AutofacServiceProviderFactoryTests
{
    [Fact]
    public void CreateServiceProvider_NullContainerBuilder()
    {
        var factory = new AutofacServiceProviderFactory();

        var exception = Assert.Throws<ArgumentNullException>(() => factory.CreateServiceProvider(null!));

        Assert.Equal("containerBuilder", exception.ParamName);
    }
}
