using FrameAgricultureApi.ComponentLogic;
using Microsoft.AspNetCore.Mvc;

namespace FrameAgricultureApi;

[Route("api/fertiliser-applications")]
[ApiController]
public class FertiliserApplicationsController : ControllerBase
{
    private readonly FertiliserApplicationComponent _fertiliserApplication;

    public FertiliserApplicationsController(FertiliserApplicationComponent fertiliserApplicationComponent)
    {
        _fertiliserApplication = fertiliserApplicationComponent;
    }

}