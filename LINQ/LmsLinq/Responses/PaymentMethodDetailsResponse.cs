namespace LmsLinq.Responses;

record class PaymentMethodDetailsResponse(
    string MethodName,
    decimal TotalAmount,
    string CurrencyCode,
    decimal LargestAmount
);