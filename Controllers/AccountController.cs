
using apiAluno.Services;
using apiAluno.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace apiAluno.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly IAuthenticate authenticate;

        public AccountController(
            IConfiguration configuration,
            IAuthenticate authenticate)
        {
            this.configuration = configuration;
            this.authenticate = authenticate;
        }

        [HttpPost("createUser")]
        public async Task<ActionResult<UserToken>> CreateUser(RegisterModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "As senhas não são iguais");
                return BadRequest(ModelState);
            }

            var result = await authenticate.RegisterUser(
                model.Email,
                model.Password
            );

            if (result)
            {
                return Ok($"Usuario {model.Email} criado com sucesso");
            }
            else
            {
                ModelState.AddModelError("createUser", "Registro invalido");
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoginUser")]
        public async Task<ActionResult<UserToken>> LoginUser(LoginModel login)
        {
            var result = await authenticate.Authenticate(
                login.email,
                login.password
            );

            if (result)
            {
                return GenerateToken(login);
            }
            else
            {
                ModelState.AddModelError("LoginUser", "Login invalido");
                return BadRequest(ModelState);
            }
        }

        private ActionResult<UserToken> GenerateToken(LoginModel user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.email),
                new Claim(ClaimTypes.Email, user.email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var expiration = DateTime.UtcNow.AddMinutes(20);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds
            );

            return new UserToken()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiration
            };
        }
    }
}
