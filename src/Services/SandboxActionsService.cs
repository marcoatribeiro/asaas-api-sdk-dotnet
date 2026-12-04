using Asaas.Sdk.Config;
using Asaas.Sdk.Http;
using Asaas.Sdk.Models;

namespace Asaas.Sdk.Services;

/// <summary>
/// Sandbox actions service for sandbox environment operations
/// </summary>
public class SandboxActionsService : BaseService
{
    private const string PaymentReceivedNotSupported =
        "POST v3/sandbox/payments/{id}/receiveInCash is not an Asaas route, so this method sends no request. Use "
        + "SimulatePaymentConfirmationAsync to simulate the payment, or PaymentService.ConfirmCashReceiptAsync for a cash receipt.";

    private const string RefundNotSupported =
        "POST v3/sandbox/payments/{id}/refund is not an Asaas route, so this method sends no request. Use "
        + "SimulateRefundConfirmationAsync or SimulateRefundFailureAsync.";

    public SandboxActionsService(HttpClient httpClient, AsaasSdkConfig config)
        : base(httpClient, config)
    {
    }

    /// <summary>
    /// (Sandbox only) Obsolete: the route this method used to call does not exist.
    /// </summary>
    /// <exception cref="NotSupportedException">Always, when the returned task is awaited. No request is sent.</exception>
    [Obsolete(PaymentReceivedNotSupported)]
    public Task<PaymentGetResponseDto> SimulatePaymentReceivedAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<PaymentGetResponseDto>(new NotSupportedException(PaymentReceivedNotSupported));
    }

    /// <summary>
    /// (Sandbox only) Confirm the payment of a Pix or boleto charge that is not yet confirmed:
    /// POST /v3/sandbox/payment/{id}/confirm.
    /// </summary>
    public async Task<PaymentGetResponseDto> SimulatePaymentConfirmationAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/payment/{PathSegment.Escape(paymentId)}/confirm");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<PaymentGetResponseDto>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Obsolete: the route this method used to call does not exist.
    /// </summary>
    /// <exception cref="NotSupportedException">Always, when the returned task is awaited. No request is sent.</exception>
    [Obsolete(RefundNotSupported)]
    public Task<PaymentGetResponseDto> SimulateRefundAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<PaymentGetResponseDto>(new NotSupportedException(RefundNotSupported));
    }

    /// <summary>
    /// (Sandbox only) Confirm the pending refund of a boleto or Pix charge:
    /// POST /v3/sandbox/payment/{id}/refund/confirm.
    /// </summary>
    public async Task<PaymentGetResponseDto> SimulateRefundConfirmationAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/payment/{PathSegment.Escape(paymentId)}/refund/confirm");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<PaymentGetResponseDto>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Fail the pending refund of a boleto or Pix charge:
    /// POST /v3/sandbox/payment/{id}/refund/fail.
    /// </summary>
    public async Task<PaymentGetResponseDto> SimulateRefundFailureAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/payment/{PathSegment.Escape(paymentId)}/refund/fail");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<PaymentGetResponseDto>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Start a chargeback on a credit card charge: POST /v3/sandbox/payment/{id}/chargeback.
    /// </summary>
    /// <returns>
    /// The Asaas answers with a chargeback object, not a payment, so only <see cref="PaymentGetResponseDto.Id"/> is filled
    /// (with the chargeback id) and the payment fields stay null. Read the chargeback with
    /// <see cref="ChargebackService.GetPaymentChargebackAsync"/>.
    /// </returns>
    public async Task<PaymentGetResponseDto> SimulateChargebackAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/payment/{PathSegment.Escape(paymentId)}/chargeback");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<PaymentGetResponseDto>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Simulate PIX transaction received
    /// </summary>
    /// <returns>
    /// A boxed <see cref="System.Text.Json.JsonElement"/> holding the response body, not an object with one property per
    /// JSON field: <c>result.id</c> throws a <c>RuntimeBinderException</c>. Read it with
    /// <c>((JsonElement)result).GetProperty("id").GetString()</c>.
    /// </returns>
    public async Task<dynamic> SimulatePixTransactionReceivedAsync(
        object transaction,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, "v3/sandbox/pix/transactions/receive")
            .SetBody(transaction);

        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<dynamic>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Simulate transfer done
    /// </summary>
    public async Task<TransferGetResponseDto> SimulateTransferDoneAsync(
        string transferId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/transfers/{PathSegment.Escape(transferId)}/done");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<TransferGetResponseDto>(request, cancellationToken);
    }

    /// <summary>
    /// (Sandbox only) Force a charge overdue: POST /v3/sandbox/payment/{id}/overdue.
    /// </summary>
    public async Task<PaymentGetResponseDto> ForceExpireAsync(
        string paymentId,
        CancellationToken cancellationToken = default)
    {
        var requestBuilder = new RequestBuilder(HttpMethod.Post, $"v3/sandbox/payment/{PathSegment.Escape(paymentId)}/overdue");
        var request = requestBuilder.Build(GetBaseUrl());
        return await ExecuteAsync<PaymentGetResponseDto>(request, cancellationToken);
    }
}
