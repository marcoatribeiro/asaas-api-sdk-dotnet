using System.Text;
using Asaas.Sdk.Http;
using Asaas.Sdk.Models;

namespace Asaas.Sdk.Tests.Models;

/// <summary>
/// Reading the webhooks of <c>GET /v3/webhooks</c>. The Asaas reference returns <c>penalizedRequestsCount</c> for
/// every webhook, and the SDK dropped it until 2.0.1. The answer goes through <see cref="ModelConverter"/>, the same
/// path the services use.
/// </summary>
public sealed class WebhookConfigDeserializationTests
{
    [Fact]
    public async Task ConvertAsync_ShouldReadEveryField_WhenTheAsaasListsAWebhook()
    {
        // Act
        var webhook = await ReadSingleWebhookAsync("\"penalizedRequestsCount\": 3");

        // Assert
        Assert.Equal("wh-1", webhook.Id);
        Assert.Equal("Webhook", webhook.Name);
        Assert.Equal("https://hook.example/api", webhook.Url);
        Assert.Equal("a@b.c", webhook.Email);
        Assert.True(webhook.Enabled);
        Assert.False(webhook.Interrupted);
        Assert.Equal(3, webhook.ApiVersion);
        Assert.True(webhook.HasAuthToken);
        Assert.Equal("SEQUENTIALLY", webhook.SendType);
        Assert.Equal(["PAYMENT_RECEIVED", "PAYMENT_REFUNDED"], webhook.Events);
        Assert.Equal(3, webhook.PenalizedRequestsCount);
    }

    [Fact]
    public async Task ConvertAsync_ShouldReadNullPenalizedRequestsCount_WhenTheAsaasOmitsIt()
    {
        // Act
        var webhook = await ReadSingleWebhookAsync(penalizedRequestsCount: null);

        // Assert
        Assert.Null(webhook.PenalizedRequestsCount);
        Assert.Equal("wh-1", webhook.Id);
    }

    private static async Task<WebhookConfigGetResponseDto> ReadSingleWebhookAsync(string? penalizedRequestsCount)
    {
        var penalized = penalizedRequestsCount is null ? string.Empty : $", {penalizedRequestsCount}";
        var json = $$"""
            {
              "object": "list",
              "hasMore": false,
              "totalCount": 1,
              "limit": 10,
              "offset": 0,
              "data": [
                {
                  "object": "webhook",
                  "id": "wh-1",
                  "name": "Webhook",
                  "url": "https://hook.example/api",
                  "email": "a@b.c",
                  "enabled": true,
                  "interrupted": false,
                  "apiVersion": 3,
                  "hasAuthToken": true,
                  "sendType": "SEQUENTIALLY",
                  "events": ["PAYMENT_RECEIVED", "PAYMENT_REFUNDED"]{{penalized}}
                }
              ]
            }
            """;
        using var response = new HttpResponseMessage { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        var result = await ModelConverter.ConvertAsync<WebhookConfigListResponseDto>(response);

        return Assert.Single(result.Data);
    }
}
