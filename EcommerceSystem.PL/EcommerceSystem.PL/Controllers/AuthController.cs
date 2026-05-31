using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using EcommerceSystem.Result;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using EcommerceSystem.JWTSetting;
using Microsoft.Extensions.Options;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        /*------------------------------------------------------------*/
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly JwtSetting _jwtSetting;

        public AuthController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, IOptions<JwtSetting> jwtSetting)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _jwtSetting = jwtSetting.Value;
        }


        /*------------------------------------------------------------*/

        //Register
        [HttpPost]
        [Route("Register")]
        public async Task<ActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            //vaildation
            if (!ModelState.IsValid)
            {
                //valiation handling
                return BadRequest();
            }

            //map to domain model
            AppUser user = new AppUser
            {
                 FirstName = registerDto.FirstName,
                 LastName = registerDto.LastName,
                 Email= registerDto.Email,
                 UserName= registerDto.Email
            };

            // Create User in DataBase
            var identityResult = await _userManager.CreateAsync(user,registerDto.Password);
            if (!identityResult.Succeeded)
            {
                return BadRequest();
            }
            //add role to user
            var result = await _userManager.AddToRoleAsync(user, "User");
            if (!result.Succeeded)
            {
                return BadRequest();
            }
            // 
            return Ok(new { Message = "User Register Successfully!" });
        }

        /*------------------------------------------------------------*/
        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult> Login(LoginDTO loginDTO)
        {
            //validate 
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            
            var user = await _userManager.FindByEmailAsync(loginDTO.email);
            if (user == null)
            {
                return BadRequest(new {Message="invalid email or password"});
            }
            var passwordValidation = await _userManager.CheckPasswordAsync(user,loginDTO.password);
            if (!passwordValidation)
            {
                return BadRequest(new { Message = "invalid email or password" });
            }

            #region Generate Token 

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email,user.Email!),
                new Claim(ClaimTypes.Name,user.UserName!)
            };

            //get the roles of the user
            var roles = await _userManager.GetRolesAsync(user);
            //add role claim for each role of the user
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var token = GenerateToken(claims);
            #endregion

            return Ok(token);
        }

        private TokenDTO GenerateToken(List<Claim> claims)
        {
            //get the key
            var key = _jwtSetting.SecretKey;

            //turn base64 to array of bytes
            var keyInBytes= Convert.FromBase64String(key);

            // generate Symetric key
            var secretKey= new SymmetricSecurityKey(keyInBytes);

            // Generate the Credentials => hashing the key
            var creds = new SigningCredentials(secretKey,SecurityAlgorithms.HmacSha256);

            //generate the token 
            var tokenJson = new JwtSecurityToken(
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                expires: DateTime.UtcNow.AddMinutes(_jwtSetting.DurationInMinutes),
                claims: claims,
                signingCredentials: creds
                );

            //Generate the token in string (Header. Payload(claims), Signture)
            var token = new JwtSecurityTokenHandler().WriteToken(tokenJson);

            var tokenDTO = new TokenDTO
            {
                Token = token,
                Duration = _jwtSetting.DurationInMinutes
            };
            return tokenDTO;
        }
    }
}
