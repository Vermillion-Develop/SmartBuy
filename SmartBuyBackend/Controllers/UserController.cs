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
                var existedDatalog = await _context.UserDatalogs.Where(x => x.Email == request.Login).FirstOrDefaultAsync();
                if(existedDatalog == null)
                {
                    return NotFound();
                }
                if(!BCrypt.Net.BCrypt.Verify(request.Password, existedDatalog.HashedPassword))
                {
                    return NotFound();
                }
                var existedUser = await (from u in _context.Users 
                join d in _context.UserDatalogs on u.Datalogs 
                equals d.Id 
                where d.Email == request.Login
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

        [HttpPost("getRegistered")]
        public async Task<ActionResult> SignUp([FromBody] RequestSignUpDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedUser = await (from u in _context.Users 
                join d in _context.UserDatalogs 
                on u.Datalogs equals d.Id
                where d.Email == request.Email select new UserDTO()
                {
                    Id = u.Id
                }).FirstOrDefaultAsync();
                if(existedUser != null)
                {
                    return BadRequest();
                }
                string hashed = BCrypt.Net.BCrypt.HashPassword(request.Password);
                var newDataLog = new Datalogs()
                {
                    Email = request.Email,
                    HashedPassword = hashed 
                };
                await _context.UserDatalogs.AddAsync(newDataLog);
                await _context.SaveChangesAsync();

                var newUser = new User()
                {
                  Datalogs = newDataLog.Id,
                  CreatedAt = DateTime.UtcNow,
                  Name = request.Name,
                  SecondName = request.SecondName,
                  Patronymic = request.Patronymic,
                  LastSeenAt = DateTime.UtcNow,
                  Phone = request.Phone,
                  Role = request.Role,
                  IsPersonalityData = true
                };
                await _context.Users.AddAsync(newUser);
                await  _context.SaveChangesAsync();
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
