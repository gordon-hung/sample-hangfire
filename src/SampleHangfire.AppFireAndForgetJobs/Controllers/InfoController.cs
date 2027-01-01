using Microsoft.AspNetCore.Mvc;
using SampleHangfire.ServiceDefaults.Controllers;

namespace SampleHangfire.AppFireAndForgetJobs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
