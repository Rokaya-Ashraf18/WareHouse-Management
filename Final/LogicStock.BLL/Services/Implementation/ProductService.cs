using AutoMapper;
using LogicStock.BLL.ModelDTOs.ProductDTOs.LogicStock.BLL.ModelDTOs.ProductDTOs;

namespace LogicStock.BLL.Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> productRepo;
        private readonly IMapper mapper;
        public ProductService(IRepository<Product> productRepo, IMapper mapper)
        {
            this.productRepo = productRepo;
            this.mapper = mapper;
        }

        public async Task<bool> CreateProduct(CreateProductDTO dto)
        {
            Product newProduct = mapper.Map<Product>(dto);
            await productRepo.AddAsync(newProduct);
            await productRepo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var exist = await productRepo.GetByIdAsync(id);
            if (exist is null)
                return false;
            exist.IsActive = false;
            await productRepo.Update(id, exist);
            await productRepo.SaveAsync();
            return true;
        }

        public async Task<List<ProductDTO>> GetAllProducts()
        {
            var products = await productRepo.GetAllAsync();

            return mapper.Map<List<ProductDTO>>(products);
        }

        public async Task<ProductDTO?> GetProductById(int id)
        {
            var exist = await productRepo.GetByIdAsync(id);
            return mapper.Map<ProductDTO>(exist);
        }

        public async Task<ProductDTO?> GetProductBySKU(string sku)
        {
            var products = await productRepo.GetAllAsync();
           var target= products.FirstOrDefault(p => p.SKU == sku);
            return mapper.Map<ProductDTO>(target);
        }

        public async Task<ProductDetailsDTO?> GetProductDetails(int id)
        {
            var product = await productRepo.GetByIdAsync(id, p => p.Category,
            p => p.Supplier,
            p => p.StockLevels);
            return mapper.Map<ProductDetailsDTO>(product);
        }

        public async Task<bool> UpdateProduct(int id, UpdateProductDTO dto)
        {
            var product = await productRepo.GetByIdAsync(id);

            if (product is null)
                return false;

            mapper.Map(dto, product);

            await productRepo.Update(id, product);
            await productRepo.SaveAsync();

            return true;
        }
    }
}
