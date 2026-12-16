using JWTWEBAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ITokenGeneratorService _tokenGeneratorService;
        
        public TokenController(ITokenGeneratorService tokenGeneratorService)
        {
            _tokenGeneratorService = tokenGeneratorService;
        }

        [HttpGet]
        [Route("genrate/{username}/{password}")]
        public IActionResult Get(string username, string password)
        {
            if (username == "admin" || password == "admin")
            {  
                 var accessToken=_tokenGeneratorService.GenerateToken(username, password);
                return Ok(accessToken);
            }
            else
            {
                return Unauthorized();
            }
        }
    }
}
