namespace HamburgueriaZ.DTO
{
    public record class OrderResume
    {
        public string Customer { get; set; } = string.Empty;
        public bool HasBacon { get; set; }
        public bool HasCheese { get; set; }
        public bool HasOnion { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
    }
}
