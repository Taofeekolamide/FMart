namespace FMart.Application.Features.Identity.RegisterCustomer;

public sealed record RegisterCustomerResponse(Guid UserId, string UserName, string Email, string Message);