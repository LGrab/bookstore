using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Persistence.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _dbContext;

    public CartRepository(AppDbContext context)
    {
        _dbContext = context;
    }

    public async Task<Cart?> GetCartById(Guid cartId, CancellationToken ct)
    {
        return await _dbContext.Carts
            .Include(x => x.CartItems)
            .FirstOrDefaultAsync(x => x.Id == cartId, ct);
    }

    public async Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken ct)
    {
        return await _dbContext.Carts
            .Include(x => x.CartItems)
            .FirstOrDefaultAsync(x => x.CustomerId == customerId, ct);
    }

    public async Task AddAsync(Cart newCart, CancellationToken cancellationToken = default)
    {
        await _dbContext.Carts
            .AddAsync(newCart, cancellationToken);
    }
}