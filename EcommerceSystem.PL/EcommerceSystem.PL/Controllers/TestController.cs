using EcommerceSystem.JWTSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /*----------------------------------------------------------------------*/


        /*----------------------------------------------------------------------*/

        /*----------------------------------------------------------------------*/
        [HttpGet]
        [Route("TestAuthV1")]
        [Authorize]
        public ActionResult Get1()
        {
            return Ok("you are authenticated ");
        }
        /*----------------------------------------------------------------------*/
        [HttpGet]
        [Route("TestAuthV2")]
        [Authorize(policy: "UserOnly")]
        public ActionResult Get2()
        {
            return Ok("you are authenticated as User");
        }
        /*----------------------------------------------------------------------*/
        [HttpGet]
        [Route("TestAuthV3")]
        [Authorize(policy: "AdminOnly")]
        public ActionResult Get3()
        {
            return Ok("you are authenticated as Admin");
        }
    }
}
