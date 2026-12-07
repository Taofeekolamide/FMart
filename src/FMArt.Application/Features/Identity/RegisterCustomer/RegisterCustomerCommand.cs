using MediatR;

namespace FMart.Application.Features.Identity.RegisterCustomer;

public sealed record RegisterCustomerCommand(string UserName, string Email, string Password) : IRequest<RegisterCustomerResponse>;