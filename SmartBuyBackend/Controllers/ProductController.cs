using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using SmartBuyBackend.Data;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;
using SmartBuyShared.RequestsDTO;

namespace SmartBuyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly AppDataContext _context;
        public ProductController(AppDataContext context)
        {
            _context = context;
        }
        [HttpGet("getCategories")]
        public async Task<ActionResult<List<Category>>> GetCategories()
        {
            try
            {
                var list = await _context.Categories.ToListAsync();
                return Ok(list); 
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, errorMessage);
            }
        }

        [HttpGet("getSecondCategories")]
        public async Task<List<SecondCategoryDTO>?> GetSecondCategories()
        {
            try
            {
                var list = await (from c in _context.SecondCategories 
                                join
                                k in _context.Categories on c.IdCategory equals k.Id 
                                select new SecondCategoryDTO()
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    IdCategory = c.IdCategory,
                                    CategoryName = k.Name
                                }).ToListAsync();
                if(list == null)
                {
                    return null;
                }
                return list;
            }
            catch(Exception ex)
            {
                return null;
            }
        }
        [HttpGet("getProducts")]
        public async Task<ActionResult<List<ProductDTO>?>> GetProductAsync()
        {
            try
            {
                var list = await (from p in _context.Products
                join c in _context.SecondCategories on p.SecondCategory equals c.Id
                join k in _context.Categories on c.IdCategory equals k.Id 
                select new ProductDTO()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Cost = p.Cost,
                    Description = p.Description,
                    IsAvailable = p.IsAvailable,
                    SecondCategory = p.SecondCategory,
                    IsAdult = p.IsAdult,
                    Seller = p.Seller,
                    ///////////////////
                    SecondCategoryName = c.Name,
                    CategoryId = c.IdCategory,
                    CategoryName = k.Name,
                    ImagesProd = _context.ProductImages.Where(x => x.IdProduct == p.Id).ToList()
                }).ToListAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }

        [HttpGet("getCart")]
        public async Task<ActionResult<ApiResult<List<ProductInCartDTO>>>> GetProductsInCart(int userId)
        {
            try
            {
                var list = await (from c in _context.ProductInCarts
                                    join p in _context.Products on c.IdProduct equals p.Id
                                    join s in _context.SecondCategories on p.SecondCategory equals s.Id
                                    join m in _context.Users on p.Seller equals m.Id
                                    where c.IdUser == userId select new ProductInCartDTO()
                                    {
                                        IdOrder = c.IdOrder,
                                        IdProduct = c.IdProduct,
                                        IdUser = c.IdUser,
                                        Quantity = c.Quantity,
                                        IsSelected = c.IsSelected,
                                        TotalCost = c.TotalCost,
                                        /////////////////////////
                                        ProductName = p.Name,
                                        ProductCost = p.Cost,
                                        Description = p.Description,
                                        IsAvailable = p.IsAvailable,
                                        SecondCategoryName = s.Name,
                                        SellerName = m.Name
                                    }).ToListAsync();
                                    return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }
    }
}
