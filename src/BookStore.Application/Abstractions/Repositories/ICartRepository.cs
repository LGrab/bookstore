using BookStore.Domain.Entities;

namespace BookStore.Application.Abstractions.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    
    Task AddAsync(Cart newCart, CancellationToken cancellationToken = default);
}