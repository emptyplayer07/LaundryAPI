
using LaundryApi.Models;

namespace LaundryApi.Interface;

public interface IMembershipService
{
    Task<List<MembershipPlan>> GetMembershipPlansAsync(bool active);
}
