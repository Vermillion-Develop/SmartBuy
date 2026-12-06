using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBuyBackend.Data;
using SmartBuyShared.Models;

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
        public async Task<List<Category>?> GetCategories()
        {
            try
            {
                var list = await _context.Categories.ToListAsync();
                if(list == null || list.Count < 1)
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
    }
}
