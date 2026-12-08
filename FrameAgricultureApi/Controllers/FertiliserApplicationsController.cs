using FrameAgricultureApi.ComponentLogic;
using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Outputs;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace FrameAgricultureApi;

[Route("api/fertiliser-applications")]
[ApiController]
[ApiVersion(0.0)]
[Produces(MediaTypeNames.Application.Json)]
public class FertiliserApplicationsController : ControllerBase
{
    private readonly FertiliserApplicationComponent _fertiliserApplication;
    private readonly FertiliserApplicationInputLookup _inputLookup;

    public FertiliserApplicationsController(FertiliserApplicationComponent fertiliserApplicationComponent,
        FertiliserApplicationInputLookup inputLookup)
    {
        _fertiliserApplication = fertiliserApplicationComponent;
        _inputLookup = inputLookup;
    }

    /// <summary>Returns annual rainfall, monthly climate inputs and rainfall-event probabilities for a grid cell.</summary>
    [HttpGet("physical-inputs/{gridCell:int}")]
    [ProducesResponseType(typeof(FertiliserApplicationPhysicalInputLookupOutput), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult GetPhysicalInputs([FromRoute] int gridCell)
    {
        try
        {
            return Ok(_inputLookup.GetPhysicalInputs(gridCell));
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    /// <summary>Resolves N2O-N, monthly NH3-N and reference emission factors as proportions.</summary>
    /// <remarks>Use the physical-inputs response as PhysicalInputs. Monthly applications must include all twelve months.</remarks>
    [HttpPost("emission-factors")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(FertiliserApplicationMitigatedEmissionsFertiliserRequestEmissionFactors), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult GetEmissionFactors([FromBody] FertiliserApplicationEmissionFactorsRequest request)
    {
        try
        {
            return Ok(_inputLookup.GetEmissionFactors(request.PhysicalInputs, request.FertiliserType,
                request.Total_N_Applied, request.FertiliserApplications, request.AlkalineSoil));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ArithmeticException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    /// <summary>Calculates fertiliser application emissions using the supplied inputs, emission factors and mitigation factors.</summary>
    [HttpPost("emissions")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(FertiliserApplicationEmissions), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult CalculateEmissions([FromBody] FertiliserApplicationMitigatedEmissionsFertiliserRequest request)
    {
        if (!Enum.IsDefined(request.Inputs.FertiliserType) || request.Inputs.FertiliserType == FertiliserType.Unfertilised)
        {
            return BadRequest($"Unsupported fertiliser type '{request.Inputs.FertiliserType}'.");
        }

        if (CalculationConstants.MonthsOfYear.Any(month =>
            !request.Inputs.FertiliserApplications.ContainsKey(month) ||
            !request.EmissionFactors.NH3_N_MonthlyEmissionFactor.ContainsKey(month)))
        {
            return BadRequest("Provide fertiliser applications and NH3-N emission factors for all twelve months.");
        }

        try
        {
            return Ok(_fertiliserApplication.FertiliserApplicationEmissions(request));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ArithmeticException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}