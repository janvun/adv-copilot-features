using EventRegistration.API.Tests.Infrastructure;
using FluentAssertions;
using System.Net;

namespace EventRegistration.API.Tests.EndToEndTests;

public class RateLimitingTests : TestBase
{
    public RateLimitingTests(EventRegistrationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task GlobalLimiter_After100RequestsFromSameClient_ShouldReturnTooManyRequests()
    {
        for (var requestNumber = 0; requestNumber < 100; requestNumber++)
        {
            using var response = await Client.GetAsync($"/unmapped/{requestNumber}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        using var rejectedResponse = await Client.GetAsync("/unmapped/over-limit");

        rejectedResponse.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }
}
