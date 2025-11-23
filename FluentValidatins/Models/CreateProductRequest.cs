using FluentValidatins.Enum;
using System.ComponentModel.DataAnnotations;


namespace FluentValidatins.Models
{
    // seperate model class from validation logic
    public class CreateProductRequest
    {
        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? SKU { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime LaunchDate { get; set; }

        public ProductCategory Category { get; set; }

        public string? ImageUrl { get; set; }

        public decimal Weight { get; set; }

        public int WarrantPeriodMonths { get; set; }

        public bool IsReturnable { get; set; }

        public string? ReturnPolicyDescription { get; set; }

        public List<string> Tags { get; set; } = new List<string>();
    }
}

