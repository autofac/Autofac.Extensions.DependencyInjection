// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Extensions.DependencyInjection.Test;

public class AutofacRegistrationTestsSplit
{
    [Fact]
    public void PopulateThrowsForNullBuilder()
    {
        Assert.Throws<ArgumentNullException>(() => AutofacRegistration.Populate(null!, Enumerable.Empty<ServiceDescriptor>()));
    }

    [Fact]
    public void PopulateThrowsForNullDescriptors()
    {
        Assert.Throws<ArgumentNullException>(() => new ContainerBuilder().Populate(null!));
    }

    [Fact]
    public void ServiceScopeFactoryIsRegistered()
    {
        var builder = new ContainerBuilder();
        builder.Populate(Enumerable.Empty<ServiceDescriptor>());
        var container = builder.Build();

        container.AssertImplementation<IServiceScopeFactory, AutofacServiceScopeFactory>();
    }

    [Fact]
    public void PopulateDoesNotAddKeyedServiceMiddlewareMoreThanOnce()
    {
        var builder = new ContainerBuilder();
        builder.Populate([]);
        builder.Populate([]);
        var middlewareCount = 0;

        // Subscribed after both Populate calls so it observes each pipeline after
        // any middleware added by Populate's own registration handlers.
        var isRegistered = false;
        builder.ComponentRegistryBuilder.Registered += (_, e) =>
        {
            if (isRegistered)
            {
                return;
            }

            e.ComponentRegistration.PipelineBuilding += (_, pipeline) =>
            {
                middlewareCount = pipeline.Middleware.OfType<KeyedServiceMiddleware>().Count();
            };

            isRegistered = true;
        };

        _ = builder.Build();

        Assert.Equal(1, middlewareCount);
    }
}
