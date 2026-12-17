namespace LaundryAPI.Models
{
    public class Customer
    {
        public Guid CustomerId { get; set; }

        public string? FullName { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? PrimaryAddress { get; set; }

        public string? ActiveMembership { get; set; }

        public long TotalCount { get; set; }
    }
}
