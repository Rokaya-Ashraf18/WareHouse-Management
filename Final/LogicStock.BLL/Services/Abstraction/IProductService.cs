using LogicStock.BLL.ModelDTOs.ProductDTOs.LogicStock.BLL.ModelDTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Abstraction
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProducts();

        Task<ProductDTO?> GetProductById(int id);

        Task<bool> CreateProduct(CreateProductDTO dto);

        Task<bool> UpdateProduct(int id, UpdateProductDTO dto);

        Task<bool> DeleteProduct(int id);

        Task<ProductDTO?> GetProductBySKU(string sku);

        Task<ProductDetailsDTO?> GetProductDetails(int id);



    }
}
