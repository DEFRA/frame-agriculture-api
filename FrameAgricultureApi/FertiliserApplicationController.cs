using FrameAgricultureApi.ComponentLogic;
using Microsoft.AspNetCore.Mvc;

namespace FrameAgricultureApi;

[Route("api/fertiliser-application")]
[ApiController]
public class FertiliserApplicationController : ControllerBase
{
    private readonly FertiliserApplicationComponent _fertiliserApplication;
    
    public FertiliserApplicationController(FertiliserApplicationComponent fertiliserApplicationComponent)
    {
        _fertiliserApplication = fertiliserApplicationComponent;
    }

}
