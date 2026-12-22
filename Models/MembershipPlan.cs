
using System.Text.Json.Serialization;

namespace LaundryApi.Models;

public class MembershipPlan
{
    [JsonPropertyName("plan_id")]
    public Guid PlanId { get; set; }

    [JsonPropertyName("plan_name")]
    public string? PlanName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("discount_rate")]
    public decimal DiscountRate { get; set; }

    [JsonPropertyName("free_pickup_quota")]
    public int FreePickupQuota { get; set; }

    [JsonPropertyName("free_delivery_quota")]
    public int FreeDeliveryQuota { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }

    [JsonPropertyName("benefits")]
    public List<MembershipBenefit> Benefits { get; set; } = new();
}

public class MembershipBenefit
{
    [JsonPropertyName("benefit_id")]
    public Guid BenefitId { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("benefit_type")]
    public string? BenefitType { get; set; }

    [JsonPropertyName("benefit_value")]
    public decimal BenefitValue { get; set; }
}
