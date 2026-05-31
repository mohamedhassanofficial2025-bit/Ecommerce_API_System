using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        /*----------------------------------------------------------------------*/
        private readonly RoleManager<AppRole> _roleManager;

        /*----------------------------------------------------------------------*/
        public RoleController(RoleManager<AppRole> roleManager)
        {
            _roleManager = roleManager;
        }

        /*----------------------------------------------------------------------*/
        [HttpPost]
        [Route("CreateRole")]
        public async Task<ActionResult> CreateRole(RoleDTO roleDTO)
        {

            //create role
            AppRole role = new AppRole()
            {
                Name= roleDTO.RoleName
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Role Created");
        }
    }
}
