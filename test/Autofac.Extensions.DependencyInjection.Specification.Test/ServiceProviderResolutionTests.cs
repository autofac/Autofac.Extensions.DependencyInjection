// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Extensions.DependencyInjection.Specification.Test;

// Most of the functionality is verified via the specification tests. These are some extras for error handling, etc.
public class ServiceProviderResolutionTests
{
    [Fact]
    public void GetRequiredServiceThrowsInvalidOperationWhenResolutionFails()
    {
        var builder = new ContainerBuilder();
        using var provider = new AutofacServiceProvider(builder.Build());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<DivideByZeroException>());
    }
}
