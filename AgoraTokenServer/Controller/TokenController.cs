using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class TokenController : ControllerBase
{
    private readonly IConfiguration _config;

    public TokenController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public IActionResult GetToken([FromQuery] string channelName, [FromQuery] uint uid = 0)
    {
        var appId = _config["Agora:AppId"];
        var appCertificate = _config["Agora:AppCertificate"];

        if (string.IsNullOrEmpty(channelName))
            return BadRequest(new { error = "channelName is required" });

        var expireTs = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 3600;

        var token = AgoraTokenBuilder.BuildTokenWithUid(
            appId!,
            appCertificate!,
            channelName,
            uid,
            expireTs
        );

        return Ok(new { token });
    }
}
