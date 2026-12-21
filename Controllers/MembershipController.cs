
using LaundryApi.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LaundryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembershipController : ControllerBase
{
    private readonly IMembershipService _membershipService;
    private readonly ILogger<MembershipController> _logger;

    public MembershipController( IMembershipService membershipService, ILogger<MembershipController> logger)
    {
        _membershipService = membershipService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetMembershipPlans( [FromQuery] bool active = true)
    {
        _logger.LogInformation( "Start GetMembershipPlans. Active: {Active}", active);

        try
        {
            var data = await _membershipService.GetMembershipPlansAsync(active);

            return Ok(new
            {
                success = true,
                message = "Membership plans retrieved successfully",
                data
            });
        } catch (Exception ex)
        {
            _logger.LogError(ex, "Error GetMembershipPlans");

            return StatusCode(500, new
            {
                success = false,
                message = "Failed to retrieve membership plans"
            });
        } finally
        {
            _logger.LogInformation("Finish GetMembershipPlans");
        }
    }
}
