namespace TechStore.Core.Models;

public class Cart
{
    public string Id { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = [];
    public decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);
}