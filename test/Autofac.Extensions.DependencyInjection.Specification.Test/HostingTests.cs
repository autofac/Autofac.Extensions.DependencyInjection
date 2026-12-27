// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Integration.Net10;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Autofac.Extensions.DependencyInjection.Specification.Test;

public class HostingTests : IClassFixture<WebApplicationFactory<Startup>>
{
    public HostingTests(WebApplicationFactory<Startup> appFactory)
    {
        AppFactory = appFactory;
    }

    public WebApplicationFactory<Startup> AppFactory
    {
        get;
    }

    [Fact]
    public async Task ControllerResolvesDependencyRegisteredInConfigureContainer()
    {
        var client = AppFactory.CreateClient();
        var response = await client.GetAsync(new Uri("/Date", UriKind.Relative));
        var exception = Record.Exception(() => response.EnsureSuccessStatusCode());
        Assert.Null(exception);
    }
}
