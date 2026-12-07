using FMart.Application.Common.Interfaces;
using FMart.Domain.Entities;
using MediatR;
using FMart.Application.Common.Exceptions;

namespace FMart.Application.Features.Identity.RegisterCustomer;

public sealed class RegisterCustomerHandler : IRequestHandler<RegisterCustomerCommand, RegisterCustomerResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ICustomerProfileRepository _customerProfileRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCustomerHandler(IUserRepository userRepository, ICustomerProfileRepository customerProfileRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _customerProfileRepository = customerProfileRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterCustomerResponse> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var emailExists = await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException(
                "An account with this email address already exists.");
        }

        var userNameExists = await _userRepository.ExistsByUserNameAsync(request.UserName, cancellationToken);

        if (userNameExists)
        {
            throw new ConflictException(
                "This username is already taken.");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = User.CreateCustomer(request.UserName, request.Email, passwordHash);

        var customerProfile = CustomerProfile.Create(user.Id);

        _userRepository.Add(user);
        _customerProfileRepository.Add(customerProfile);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterCustomerResponse(user.Id, user.UserName, user.Email, "Customer registered successfully.");
    }
}