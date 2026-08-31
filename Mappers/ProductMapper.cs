using DTOs;
using HadayaModels;

namespace HadayaMapper
{
    public static class ProductMapper
    {
        public static ProductresponseDto ToDto(Product model)
        {
            return new ProductresponseDto
            {
                ProductId = model.ProductId,
                Name = model.Name,
                imgURL = model.imgURL,
                price = model.price
            };
        }

        public static Product ToModel(createProductDto dto)
        {
            return new Product
            {
                ProductId = dto.ProductId,
                Name = dto.Name,
                imgURL = dto.imgURL,
                price = dto.price
            };
        }

            public static void UpdateProduct(UpdateProductDto dto , Product model)
        {
            if(dto.Price!=0)model.price = dto.Price;
            if(dto.imgURL!=null)model.imgURL =dto.imgURL;
        }
        }
    }
