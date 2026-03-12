namespace PolyHoly.DataLayer;

public class MarketDto
{
    public string Id { get; set; }
    public string Question { get; set; }
    public string Slug { get; set; }
    public string Outcomes { get; set; }
    public string OutcomePrices { get; set; }
    public string ClobTokenIds { get; set; }
    public bool AcceptingOrders { get; set; }
    public decimal BestBid { get; set; }
    public decimal BestAsk { get; set; }
    public decimal Spread { get; set; }
}