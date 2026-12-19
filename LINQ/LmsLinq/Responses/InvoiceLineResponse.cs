namespace LmsLinq.Responses;

public record InvoiceLineResponse(
    decimal TotalAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    IEnumerable<InvoiceLineDetails> Items
);

public record InvoiceLineDetails(
    string Description,
    decimal? LineAmount
);