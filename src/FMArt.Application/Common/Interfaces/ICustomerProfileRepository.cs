using FMart.Domain.Entities;

namespace FMart.Application.Common.Interfaces;

public interface ICustomerProfileRepository
{
    void Add(CustomerProfile customerProfile);
}