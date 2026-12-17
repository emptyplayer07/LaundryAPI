
using LaundryApi.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LaundryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomerController> _logger;

    public CustomerController(
        ICustomerService customerService,
        ILogger<CustomerController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] string? customerName,
        [FromQuery] string? phone,
        [FromQuery] string? email,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0)
    {
        try
        {
            _logger.LogInformation(
                "Start GetCustomers Controller");

            if (limit <= 0 || offset < 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Limit must be greater than 0 and offset cannot be negative."
                });
            }

            var result = await _customerService.GetCustomersAsync(
                customerName,
                phone,
                email,
                limit,
                offset
            );

            return Ok(new
            {
                success = true,
                message = "Customer data retrieved successfully",
                data = result
            });
        } catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error GetCustomers Controller");

            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while retrieving customer data."
            });
        } finally
        {
            _logger.LogInformation(
                "Finish GetCustomers Controller");
        }
    }
}
