using MediatR;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.brand;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.AddBrand
{
    public class AddBrandCommandHandler : IRequestHandler<AddBrandCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public AddBrandCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(
            AddBrandCommand request,
            CancellationToken cancellationToken)
        {
            var brand = new Brand
            {
                Name = request.Name
            };

            await _context.Brands.AddAsync(brand, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}