
using LaundryAPI.Models;

namespace LaundryApi.Interface;

public interface ICustomerService
{
    Task<List<Customer>> GetCustomersAsync(
        string? customerName,
        string? phone,
        string? email,
        int limit,
        int offset
    );
}
