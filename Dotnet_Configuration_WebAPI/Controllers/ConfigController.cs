using Dotnet_Configuration_WebAPI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Dotnet_Configuration_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _optionsSettings;

        public ConfigController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _optionsSettings = options.Value;
        }

        [HttpGet]
        public IActionResult GetConfig()
        {
            var manualSection = _configuration.GetSection("MySettings");
            var manualSettings = new MySettings
            {
                ApplicationName = manualSection["ApplicationName"] ?? "",
                Version = manualSection["Version"] ?? "",
                MaxItems = int.TryParse(manualSection["MaxItems"], out int max) ? max : 0
            };

            var optionsSettings = _optionsSettings;

            return Ok(new
            {
                ManualRead = manualSettings,
                OptionsPattern = optionsSettings
            });
        }
    }
}
