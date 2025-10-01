using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_API.DTO;
using Project_API.Models;

namespace Project_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private PRN_ProjectContext _context;

        public UserController(PRN_ProjectContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUsers()
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                var userDTOs = _mapper.Map<IEnumerable<UserDTO>>(users);
                return Ok(userDTOs);
            }
            catch (Exception ex)
            {
                return Conflict(ex);
            }
        }

        [HttpGet("GetUserById/{userId}")]
        public async Task<User> GetUserById(int userId)
        {
            var existuser = _context.Users.FirstOrDefault(x => x.UserId == userId);

            return existuser;

        }


        [HttpGet("GetUserById/{Email}/{password}")]
        public async Task<ActionResult<User>> Login( string Email, string password)
        {
            try
            {
                var existuser = _context.Users.FirstOrDefault(x => x.Email.EndsWith(Email));

                if (existuser == null)
                {
                    return NotFound("Does not have acc!");
                }
                var success = _context.Users.FirstOrDefault(x => x.Password.EndsWith(password));

                if (success == null)
                {
                    return NotFound("Password is not correct!");
                }

                return Ok(existuser);

            }
            catch(Exception ex)
            {
                return Conflict(ex);

            }

        }

        [HttpPost("CreateUser")]
        public IActionResult CreateNewUser(UserDTO user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("User data is null");
                }

                // Check if email already exists
                var existingUser = _context.Users.FirstOrDefault(x => x.Email == user.Email);
                if (existingUser != null)
                {
                    return Conflict("Email is already in use. Please try a different email.");
                }

                var newuser = new User
                {
                    Username = user.Username,
                    Password = user.Password,
                    Email = user.Email,
                    Role = user.Role,
                    Description = user.Description,
                    Img = user.Img
                };

                _context.Users.Add(newuser);
                _context.SaveChanges();

                return Ok("User created successfully.");
            }
            catch (Exception ex)
            {
                return Conflict(ex);
            }
        }


        [HttpPut("{userId}")]
        public IActionResult EditUser(int userId, UserDTO user)
        {
            try
            {
                var existuser = _context.Users.FirstOrDefault(x => x.UserId == userId);
                if(existuser == null || user == null)
                {
                    return NotFound("Does not have account! Plz create new account!");
                }

                existuser.Username = user.Username;
                existuser.Password = user.Password;
                existuser.Email = user.Email;
                existuser.Role = user.Role;
                existuser.Description = user.Description;
                existuser.Img = user.Img;

                 _context.Users.Update(existuser);
                var rowAffected = _context.SaveChanges();
                return Ok(rowAffected);

            }
            catch (Exception ex)
            {
                return Conflict(ex);
            }
        }

//        [HttpDelete("{userId}")]
//public async Task<IActionResult> DeleteUser(int userId)
//{
//    try
//    {
//        // Tìm người dùng và bao gồm tất cả các bài viết của họ
//        var existUser = await _context.Users.Include(u => u.Articles)
//                                            .ThenInclude(a => a.Categories)
//                                            .FirstOrDefaultAsync(x => x.UserId == userId);

//        if (existUser == null)
//        {
//            return NotFound("Account does not exist! Please create a new account.");
//        }

//        // Xóa tất cả các bản ghi liên quan trong bảng ArticlesCategories
//        foreach (var article in existUser.Articles)
//        {
//            _context.Categories.RemoveRange(article.Categories);
//        }

//        // Xóa tất cả các bài viết liên quan đến người dùng
//        _context.Articles.RemoveRange(existUser.Articles);

//        // Xóa người dùng
//        _context.Users.Remove(existUser);

//        // Lưu thay đổi vào cơ sở dữ liệu
//        var rowsAffected = await _context.SaveChangesAsync();
//        return Ok(rowsAffected);
//    }
//    catch (Exception ex)
//    {
//        return Conflict(ex.Message);
//    }
//}


    }
}
