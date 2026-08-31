using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Interfaces;
using DTOs;

namespace Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly ICartItemService _cartService;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartItemService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCart()
        {
            var items = await _cartService.ListAllCartItemsAsync();
            return Ok(items);
        }


        [HttpPost("items")]
        [Authorize]
        public async Task<IActionResult> AddItem([FromBody] createItemsDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.ProductId))
                return BadRequest(new { message = "Product id is required" });

            await _cartService.CreateCartItemAsync(dto.ProductId, dto.Quantity);
            return StatusCode(201, new { message = "Item added to cart" });
        }

        [HttpPut("items/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateCartItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _cartService.UpdateCartItemAsync(id, dto.Quantity);
            return NoContent();
        }

        [HttpDelete("items/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteItem(int id)
        {
            await _cartService.DeleteCartItemAsync(id);
            return NoContent();
        }
        public class UpdateCartItemDto
        {
            public int Quantity { get; set; }
        }
    }
}
