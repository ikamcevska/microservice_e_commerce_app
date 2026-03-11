using CatalogService.Entities;

namespace CatalogService.Repositories
{
    public interface IBrandRepository
    {
        Task<IEnumerable<ProductBrand>> GetAllBrands();
        Task<ProductBrand> GetByIdAsync(string id);
    }
}
