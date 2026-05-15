using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("ipLimiter")]
public class BaseApiController : ControllerBase
{
}