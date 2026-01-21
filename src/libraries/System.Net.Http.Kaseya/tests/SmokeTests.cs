// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Xunit;

namespace System.Net.Http.Kaseya.Tests;

public sealed class SmokeTests
{
    [Fact]
    public void CanReferenceLibraryAssembly()
    {
        Assert.NotNull(typeof(System.Net.Http.Kaseya.Placeholder));
    }
}
