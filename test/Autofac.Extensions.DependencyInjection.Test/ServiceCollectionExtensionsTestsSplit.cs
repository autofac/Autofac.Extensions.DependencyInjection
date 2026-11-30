// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Extensions.DependencyInjection.Test;

public sealed class ServiceCollectionExtensionsTestsSplit
{
    [Fact]
    public void AddAutofacAddsAutofacServiceProviderFactoryToCollection()
    {
        var collection = new ServiceCollection();

        collection.AddAutofac();

        var service = collection.FirstOrDefault(s => s.ServiceType == typeof(IServiceProviderFactory<ContainerBuilder>));
        Assert.NotNull(service);
        Assert.Equal(ServiceLifetime.Singleton, service.Lifetime);
    }
}
