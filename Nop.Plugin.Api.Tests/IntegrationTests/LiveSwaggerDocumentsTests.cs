using System.Net;
using System.Text.Json;
using NUnit.Framework;
using TestAssert = NUnit.Framework.Assert;

namespace Nop.Plugin.Api.Tests.IntegrationTests;

public partial class LiveApiTests
{
    [Test]
    public async Task SwaggerDocumentsSeparateAudiencesAndKeepLegacyDocument()
    {
        using var backendResponse = await _client.GetAsync("/api/swagger/api-backend/swagger.json");
        using var storefrontResponse = await _client.GetAsync("/api/swagger/api-frontend/swagger.json");
        using var legacyResponse = await _client.GetAsync("/api/swagger/v1/swagger.json");

        TestAssert.That(backendResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        TestAssert.That(storefrontResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        TestAssert.That(legacyResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var backend = JsonDocument.Parse(await backendResponse.Content.ReadAsStringAsync());
        using var storefront = JsonDocument.Parse(await storefrontResponse.Content.ReadAsStringAsync());
        using var legacy = JsonDocument.Parse(await legacyResponse.Content.ReadAsStringAsync());

        TestAssert.That(backend.RootElement.GetProperty("info").GetProperty("title").GetString(), Is.EqualTo("nopCommerce Web API for backend"));
        TestAssert.That(storefront.RootElement.GetProperty("info").GetProperty("title").GetString(), Is.EqualTo("nopCommerce Web API for public store"));
        TestAssert.That(ContainsPath(backend, "/api/products"), Is.True);
        TestAssert.That(ContainsPath(backend, "/api/checkout_attributes"), Is.False);
        TestAssert.That(ContainsPath(storefront, "/api/checkout_attributes"), Is.True);
        TestAssert.That(ContainsPath(storefront, "/api/products"), Is.False);
        TestAssert.That(ContainsPath(backend, "/api/countries"), Is.True);
        TestAssert.That(ContainsPath(storefront, "/api/countries"), Is.True);
        TestAssert.That(ContainsPath(legacy, "/api/products"), Is.True);
        TestAssert.That(ContainsPath(legacy, "/api/checkout_attributes"), Is.True);
    }

    private static bool ContainsPath(JsonDocument document, string path) =>
        document.RootElement.GetProperty("paths").TryGetProperty(path, out _);
}
