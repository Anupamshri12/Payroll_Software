using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PolicyManagement.Data;
using PolicyManagement.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PolicyManagement.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : Controller
    {
        private readonly AppDbContext _dbcontext;
        private readonly GenerateToken generateToken;
        public CompanyController(AppDbContext dbcontext, GenerateToken _generate)
        {
            _dbcontext = dbcontext;
            generateToken = _generate;
        }


        [HttpPost]
        [Route("register")]
        public IActionResult CompanyRegister(CompanyRegister register)
        {
            var createnewcompany = new Company
            {
                CompanyName = register.CompanyName,
                FullName = register.FullName,
                Email = register.Email,
                Phone = register.Phone,
                Password = register.Password
            };
            _dbcontext.Companies.Add(createnewcompany);
            _dbcontext.SaveChanges();

            var newuser = new UserNew
            {
                FullName = register.FullName,
                Email = register.Email,
                Phone = register.Phone,
                CompanyId = createnewcompany.CompanyId,

                Password = register.Password,
                RoleId = 1,
                ManagerId = null
            };
            _dbcontext.UserNews.Add(newuser);
            _dbcontext.SaveChanges();

            var createpermissions = new Permission
            {
                UserId = newuser.UserId,
                ActionMethod = "*",
                Resource = "/api/"
            };
            _dbcontext.Permissions.Add(createpermissions);
            _dbcontext.SaveChanges();
            return Ok("Company registered Successfully");


        }
        [HttpPost]
        [Route("users/login")]
        public IActionResult CompanyLogin(string Email, string Password)
        {
            var user = _dbcontext.UserNews.FirstOrDefault(c => c.Email == Email && c.Password == Password);
            if (user != null)
            {
                string token = generateToken.GenerateJwtToken(user.FullName, (int)user.CompanyId, user.UserId);
                return Ok(new { token = token });
            }

            return Unauthorized("Invalid credentials");
        }
    }
    public class GenerateToken
    {
        private readonly IConfiguration _configuration;

        public GenerateToken(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateJwtToken(string FullName, int CompanyId, int UserId)
        {
            var claims = new List<Claim>
           {
               new Claim(ClaimTypes.Name, FullName),
               new Claim("CompanyId", CompanyId.ToString()),
               new Claim(ClaimTypes.NameIdentifier, UserId.ToString())
           };

            var jwtToken = new JwtSecurityToken(
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_configuration["SecretKey:jwtsecretkey"])
                    ),
                    SecurityAlgorithms.HmacSha256Signature
                )
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
