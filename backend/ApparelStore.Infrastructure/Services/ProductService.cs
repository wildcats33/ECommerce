using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;

namespace ApparelStore.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _unitOfWork.Products.GetProductsWithDetailsAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
    {
        var products = await _unitOfWork.Products.SearchProductsAsync(searchTerm);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
    {
        var products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 10)
    {
        var products = await _unitOfWork.Products.GetFeaturedProductsAsync(count);
        return products.Select(MapToDto);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        var product = new Product
        {
            Name = createProductDto.Name,
            Description = createProductDto.Description,
            Brand = createProductDto.Brand,
            Price = createProductDto.Price,
            SalePrice = createProductDto.SalePrice,
            SKU = createProductDto.SKU,
            Material = createProductDto.Material,
            CareInstructions = createProductDto.CareInstructions,
            Gender = createProductDto.Gender,
            CategoryId = createProductDto.CategoryId
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return null;

        if (updateProductDto.Name != null) product.Name = updateProductDto.Name;
        if (updateProductDto.Description != null) product.Description = updateProductDto.Description;
        if (updateProductDto.Brand != null) product.Brand = updateProductDto.Brand;
        if (updateProductDto.Price.HasValue) product.Price = updateProductDto.Price.Value;
        if (updateProductDto.SalePrice.HasValue) product.SalePrice = updateProductDto.SalePrice;
        if (updateProductDto.Material != null) product.Material = updateProductDto.Material;
        if (updateProductDto.CareInstructions != null) product.CareInstructions = updateProductDto.CareInstructions;
        if (updateProductDto.CategoryId.HasValue) product.CategoryId = updateProductDto.CategoryId.Value;
        
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        product.IsActive = false;
        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Brand = product.Brand,
            Price = product.Price,
            SalePrice = product.SalePrice,
            SKU = product.SKU,
            Material = product.Material,
            CareInstructions = product.CareInstructions,
            Gender = product.Gender,
            AverageRating = product.AverageRating,
            ReviewCount = product.ReviewCount,
            Category = product.Category != null ? new CategoryDto 
            { 
                Id = product.Category.Id, 
                Name = product.Category.Name,
                Slug = product.Category.Slug
            } : null,
            Variants = product.Variants.Select(v => new ProductVariantDto
            {
                Id = v.Id,
                Size = v.Size,
                Color = v.Color,
                StockQuantity = v.StockQuantity,
                ColorHex = v.ColorHex
            }).ToList(),
            Images = product.Images.OrderBy(i => i.DisplayOrder).Select(i => new ProductImageDto
            {
                Id = i.Id,
                ImageUrl = i.ImageUrl,
                AltText = i.AltText,
                IsPrimary = i.IsPrimary
            }).ToList()
        };
    }
}
