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
                  join i in _context.ProductImages on p.Id equals i.IdProduct
                  join s in _context.SecondCategories on p.SecondCategory equals s.Id into secGroup
                  from s in secGroup.DefaultIfEmpty()
                  join m in _context.Users on p.Seller equals m.Id into sellerGroup
                  from m in sellerGroup.DefaultIfEmpty()
                  where c.IdUser == userId && c.IdOrder == null && i.IsPrimary == true
                  select new ProductInCartDTO()
                  {
                      Id = c.Id,
                      IdOrder = c.IdOrder,
                      IdProduct = c.IdProduct,
                      IdUser = c.IdUser,
                      Quantity = c.Quantity,
                      IsSelected = c.IsSelected,
                      TotalCost = c.TotalCost,
                      ProductName = p.Name,
                      ProductCost = p.Cost,
                      Description = p.Description,
                      IsAvailable = p.IsAvailable,
                      SecondCategoryName = s != null ? s.Name : "",
                      SellerName = m != null ? m.Name : "",
                      BytedImage = i.CodedImage
                  }).ToListAsync();
                return Ok(ApiResult<List<ProductInCartDTO>>.Ok(list));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResult<List<ProductInCartDTO>>.Fail(ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpGet("getCartOrder")]
        public async Task<ActionResult<ApiResult<List<ProductInCartDTO>>>> GetProductInOrder(int userId)
        {
            try
            {
                var list = await (from c in _context.ProductInCarts
                  join p in _context.Products on c.IdProduct equals p.Id
                  join i in _context.ProductImages on p.Id equals i.IdProduct
                  join s in _context.SecondCategories on p.SecondCategory equals s.Id into secGroup
                  from s in secGroup.DefaultIfEmpty()
                  join m in _context.Users on p.Seller equals m.Id into sellerGroup
                  from m in sellerGroup.DefaultIfEmpty()
                  where c.IdUser == userId && c.IdOrder != null && i.IsPrimary == true
                  select new ProductInCartDTO()
                  {
                      Id = c.Id,
                      IdOrder = c.IdOrder,
                      IdProduct = c.IdProduct,
                      IdUser = c.IdUser,
                      Quantity = c.Quantity,
                      IsSelected = c.IsSelected,
                      TotalCost = c.TotalCost,
                      ProductName = p.Name,
                      ProductCost = p.Cost,
                      Description = p.Description,
                      IsAvailable = p.IsAvailable,
                      SecondCategoryName = s != null ? s.Name : "",
                      SellerName = m != null ? m.Name : "",
                      BytedImage = i.CodedImage
                  }).ToListAsync();
                return Ok(ApiResult<List<ProductInCartDTO>>.Ok(list));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResult<List<ProductInCartDTO>>.Fail(ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
