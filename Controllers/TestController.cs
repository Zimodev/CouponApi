using Microsoft.AspNetCore.Mvc;

namespace CouponApi.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [HttpGet("error")]
    public IActionResult Error()
    {
        throw new Exception("Intentional test exception.");
    }
}
