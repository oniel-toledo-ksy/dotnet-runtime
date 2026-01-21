// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Threading.Tasks;
using Xunit;

namespace System.Net.Http.Kaseya.Tests;

public sealed class ScenarioTests
{
    private static HttpClient CreateClient(TimeSpan? timeout = null)
    {
        var client = new HttpClient();
        if (timeout.HasValue)
        {
            client.Timeout = timeout.Value;
        }
        return client;
    }

    [Fact]
    public async Task DirectHttpsGet_Succeeds()
    {
        using HttpClient client = CreateClient(TimeSpan.FromSeconds(15));
        using HttpResponseMessage response = await client.GetAsync("https://www.example.com/");

        response.EnsureSuccessStatusCode();
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Example Domain", body);
    }

    [Fact]
    public async Task DirectHttpGet_Succeeds()
    {
        using HttpClient client = CreateClient(TimeSpan.FromSeconds(15));
        using HttpResponseMessage response = await client.GetAsync("http://httpbin.org/get");

        response.EnsureSuccessStatusCode();
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("httpbin", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ChunkedLargeResponse_ReadsAllBytes()
    {
        using HttpClient client = CreateClient(TimeSpan.FromSeconds(30));
        // httpbin returns chunked data; 64 KiB keeps runtime low but exercises chunking
        byte[] data = await client.GetByteArrayAsync("https://httpbin.org/bytes/65536");
        Assert.Equal(65536, data.Length);
    }

    [Fact]
    public async Task CancellationAndTimeout_ThrowsTaskCanceled()
    {
        using HttpClient client = CreateClient(TimeSpan.FromSeconds(1));
        await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            await client.GetAsync("https://httpbin.org/delay/3");
        });
    }

    [Fact]
    public async Task ConnectionReuse_AllowsSequentialRequests()
    {
        using var handler = new SocketsHttpHandler
        {
            MaxConnectionsPerServer = 1,
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
        };

        using var client = new HttpClient(handler, disposeHandler: false)
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        // Two sequential requests should succeed over pooled connection(s)
        using HttpResponseMessage first = await client.GetAsync("https://httpbin.org/get");
        first.EnsureSuccessStatusCode();

        using HttpResponseMessage second = await client.GetAsync("https://httpbin.org/get");
        second.EnsureSuccessStatusCode();
    }
}
