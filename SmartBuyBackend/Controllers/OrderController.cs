using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBuyBackend.Data;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        private AppDataContext _context;
        public OrderController(AppDataContext dbContext)
        {
            _context = dbContext;
        }

        [HttpGet("getAdresses")]
        public async Task <ActionResult<ApiResult<List<AdressDTO>>>> GetAdresses()
        {
            try
            {
                var list = await (from s in _context.Streets
                join d in _context.Districts on s.IdDistrict equals d.Id
                join t in _context.Towns on d.IdTown equals t.Id select new AdressDTO()
                {
                    Id = s.Id,
                    Name = s.Name,
                    IdDistrict = d.Id,
                    /////////////////
                    NameDistrict = d.Name,
                    NameTown = t.Name
                }).ToListAsync();
               return Ok(ApiResult<List<AdressDTO>>.Ok(list));
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }

        [HttpPost("addProdToCart")]
        public async Task<ActionResult> AddProductToCart([FromBody] RequestAddProductToCartDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {   var existedProd = await _context.ProductInCarts.Where(x => x.IdProduct == request.IdProduct && x.IdUser == request.IdUser && x.IdOrder == null).FirstOrDefaultAsync();
                if(existedProd != null)
                {
                    existedProd.Quantity += request.Quantity;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return StatusCode(200);
                }

                ProductInCart newProdInCart = new()
                {
                    IdOrder = null,
                    IdProduct = request.IdProduct,
                    IdUser = request.IdUser,
                    IsSelected = true,
                    Quantity = request.Quantity,
                    TotalCost = request.TotalCost
                };
                await _context.ProductInCarts.AddAsync(newProdInCart);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }

        [HttpPost("incrementProd")]
        public async Task<ActionResult> IncrementProduct([FromBody] RequestChangeQuantity request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedCartProd = await _context.ProductInCarts.Where(x => x.Id == request.IdCart && x.IdProduct == request.IdProduct).FirstOrDefaultAsync();
                if(existedCartProd == null)
                {
                    return NotFound();
                }
                existedCartProd.Quantity++;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }
        [HttpPost("dicrementProd")]
        public async Task<ActionResult> DicrementProduct([FromBody] RequestChangeQuantity request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedCartProd = await _context.ProductInCarts.Where(x => x.Id == request.IdCart && x.IdProduct == request.IdProduct).FirstOrDefaultAsync();
                if(existedCartProd == null)
                {
                    return NotFound();
                }
                existedCartProd.Quantity--;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }

        [HttpPost("deleteProdFromCart")]
        public async Task<ActionResult> DeleteProductFromCart([FromBody] RequestChangeQuantity request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedCartProd = await _context.ProductInCarts.Where(x => x.Id == request.IdCart && x.IdProduct == request.IdProduct && x.IdOrder == null).FirstOrDefaultAsync();
                if(existedCartProd == null)
                {
                    return NotFound();
                }
                _context.ProductInCarts.Remove(existedCartProd);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }

        [HttpPost("makeOrder")]
        public async Task<ActionResult> MakeOrder([FromBody] RequestMakeOrderDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Order newOrder = new()
                {
                    DateOrdered = DateTime.UtcNow,
                    DateStatusChanged = DateTime.UtcNow,
                    Delivery = request.Delivery,
                    IdBuyer = request.IdBuyer,
                    IdSeller = request.IdSeller,
                    Payment = request.Payment,
                    ProductQuantity = request.ProductQuantity,
                    TotalCost = request.TotalCost,
                    Status = OrderStatusEnum.Accepted,
                    Home = request.Home,
                    IdStreet = request.IdStreet
                };

                await _context.Orders.AddAsync(newOrder);
                await _context.SaveChangesAsync();

                for(int i = 0; i < request.Products.Count(); i++)
                {
                    var existedProd = await _context.ProductInCarts.Where(x => x.Id == request.Products[i] && x.IdUser == request.IdBuyer).FirstOrDefaultAsync();
                    if(existedProd == null)
                    {
                        return NotFound();
                    }
                    existedProd.IdOrder = newOrder.Id;
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }

        [HttpGet("getOrders")]
        public async Task<ActionResult<ApiResult<List<OrderDTO>>>> GetOrders(int userId)
        {
            try
            {
                var list = await (from o in _context.Orders
                join u in _context.Users on o.IdBuyer equals u.Id
                join s in _context.Streets on o.IdStreet equals s.Id
                join d in _context.Districts on s.IdDistrict equals d.Id
                join t in _context.Towns on d.IdTown equals t.Id where o.IdBuyer == userId
                select new OrderDTO()
                {
                    Id = o.Id,
                    DateOrdered = o.DateOrdered,
                    DateStatusChanged = o.DateStatusChanged,
                    Delivery = o.Delivery,
                    Home = o.Home,
                    IdBuyer = o.IdBuyer,
                    IdSeller = o.IdSeller == null? null : o.IdSeller,
                    IdStreet = o.IdStreet,
                    Payment = o.Payment,
                    Status = o.Status,
                    TotalCost = o.TotalCost,
                    ProductQuantity = o.ProductQuantity,
                    NameBuyer = u.Name,
                    SecondNameBuyer = u.SecondName,
                    FullAdress = new AdressDTO()
                    {
                        Id = s.Id,
                        IdDistrict = s.IdDistrict,
                        Name = s.Name,
                        NameDistrict = d.Name,
                        NameTown = t.Name
                    }
                }).ToListAsync();
                return Ok(ApiResult<List<OrderDTO>>.Ok(list));
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }

        [HttpPost("changeStatusOrder")]
        public async Task<ActionResult> ChangeStatusOrder([FromBody] RequestChangeStatusOrder request)
        {
            using var  transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedOrder = await _context.Orders.Where(x => x.Id == request.OrderId).FirstOrDefaultAsync();
                if(existedOrder == null)
                {
                    return NotFound();
                }
                existedOrder.Status = request.NewStatus;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
        }
    }
}
