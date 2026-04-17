using Customer.Application.Abstractions.Cache;
using Customer.Application.Abstractions.Messaging;
using SharedKernel;

namespace Customer.Application.Features.Customers.GetById;

public class GetUserByIdQueryHandler(ICacheService cacheService) : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        await cacheService.SetAsync("key", new UserResponse
        {
            Id = query.UserId,
            Email = "fa",
            FirstName = "fatih",
            LastName = "mandıralı",
        }, TimeSpan.FromMinutes(5));
        
        var user = await cacheService.GetAsync<UserResponse>("key");
        
        return user;
    }
}