using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBuyBackend.Data;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private AppDataContext _context;
        public UserController(AppDataContext context)
        {
            _context = context;
        }
        

        [HttpPost("getLogined")]
        public async Task<ActionResult<UserDTO>> LoginIn([FromBody] RequestLoginDTO request)
        {
            try
            {
                var existedUser = await (from u in _context.Users 
                join d in _context.UserDatalogs on u.Datalogs 
                equals d.Id 
                where d.Email == request.Login && d.HashedPassword == request.Password
                select new UserDTO()
                {
                    Id = u.Id,
                    Name =  u.Name,
                    Datalogs = u.Datalogs,
                    LastSeenAt = u.LastSeenAt,
                    IsOnline = u.IsOnline,
                    IsPersonalityData = u.IsPersonalityData,
                    Phone = u.Phone,
                    Patronymic = u.Patronymic,
                    Image = u.Image,
                    Role = u.Role,
                    SecondName = u.SecondName,
                    CreatedAt = u.CreatedAt,
                    Status = u.Status,
                    ////////////////////////
                    Email = d.Email
                }).FirstOrDefaultAsync();
                if(existedUser == null)
                {
                    return NotFound();
                }
                return Ok(existedUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }
    }
}
