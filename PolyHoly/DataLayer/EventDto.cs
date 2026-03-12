namespace PolyHoly.DataLayer;

public class EventDto
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public List<MarketDto> Markets { get; set; } = new();
}