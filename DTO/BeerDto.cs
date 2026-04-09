using Regular_Api.Models;

namespace Regular_Api.Dto
{
    public class BeerDto
    {
        public int BeerID{get; set;}
        public string? Name{get;set;}
        public int Brand {get; set;}
        public decimal Alcohol{get; set;}
    }
}