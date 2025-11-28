using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MockApiServer.Controllers.Base;
using System.Text.Json;

namespace MockApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestMockController : MockControllerBase
    {
        public TestMockController(IOptions<Models.MockSettings> settings)
            : base(settings)
        { }

        [HttpGet("GetData")]
        public IActionResult GetTestData() => GetMockResponse("GetData");

        [HttpGet("GetData2")]
        public IActionResult GetTestData2() => GetMockResponse("GetData2");

        protected override object GetMockDefaultResponse(string? methodName = null)
        {
            var result = new Dictionary<string, object>()
            {
                { "name", "default" },
                { "lenght", 10 }
            };

            return result;
        }

    }
}
