using Asaas.Sdk.Config;
using Asaas.Sdk.Services;

namespace Asaas.Sdk.Tests.Services;

/// <summary>
/// The sandbox methods whose routes the Asaas does not have must fail without sending a request, and name the method to use
/// instead. The routes of the supported methods are checked in <see cref="RouteTests"/>.
/// </summary>
public sealed class SandboxActionsServiceTests
{
    private const string BaseUrl = "https://api.example.invalid";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task SimulateRefund_ShouldThrowNotSupported_AndSendNoRequest()
    {
        // Arrange
        var handler = new CaptureHandler();
        var service = new SandboxActionsService(new HttpClient(handler), new AsaasSdkConfig { BaseUrl = BaseUrl });

        // Act
#pragma warning disable CS0618 // the obsolete method is still shipped, so it is still tested
        var exception = await Assert.ThrowsAsync<NotSupportedException>(() => service.SimulateRefundAsync("pay_1", Ct));
#pragma warning restore CS0618

        // Assert
        Assert.Contains("SimulateRefundConfirmationAsync", exception.Message);
        Assert.Contains("SimulateRefundFailureAsync", exception.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task SimulatePaymentReceived_ShouldThrowNotSupported_AndSendNoRequest()
    {
        // Arrange
        var handler = new CaptureHandler();
        var service = new SandboxActionsService(new HttpClient(handler), new AsaasSdkConfig { BaseUrl = BaseUrl });

        // Act
#pragma warning disable CS0618 // the obsolete method is still shipped, so it is still tested
        var exception = await Assert.ThrowsAsync<NotSupportedException>(() => service.SimulatePaymentReceivedAsync("pay_1", Ct));
#pragma warning restore CS0618

        // Assert
        Assert.Contains("SimulatePaymentConfirmationAsync", exception.Message);
        Assert.Contains("ConfirmCashReceiptAsync", exception.Message);
        Assert.Empty(handler.Requests);
    }
}
