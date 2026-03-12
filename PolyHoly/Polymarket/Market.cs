using System.Text.Json.Serialization;

namespace PolyHoly.Polymarket;

public class Market
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("question")]
    public string Question { get; set; }

    [JsonPropertyName("conditionId")]
    public string ConditionId { get; set; }

    [JsonPropertyName("slug")]
    public string Slug { get; set; }

    [JsonPropertyName("endDate")]
    public DateTime EndDate { get; set; }

    [JsonPropertyName("startDate")]
    public DateTime StartDate { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("outcomes")]
    public string Outcomes { get; set; }

    [JsonPropertyName("outcomePrices")]
    public string OutcomePrices { get; set; }

    [JsonPropertyName("volume")]
    public string Volume { get; set; }
    
    [JsonPropertyName("clobTokenIds")]
    public string ClobTokenIds { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; }

    [JsonPropertyName("closed")]
    public bool Closed { get; set; }

    [JsonPropertyName("questionID")]
    public string QuestionID { get; set; }

    [JsonPropertyName("umaResolutionStatus")]
    public string UmaResolutionStatus { get; set; }

    [JsonPropertyName("acceptingOrders")]
    public bool AcceptingOrders { get; set; }

    [JsonPropertyName("spread")]
    public decimal Spread { get; set; }
        
    [JsonPropertyName("bestBid")]
    public decimal BestBid { get; set; }

    [JsonPropertyName("bestAsk")]
    public decimal BestAsk { get; set; }
}