using WebApplication1.News.Domain.Model.Commands;

namespace WebApplication1.News.Domain.Model.Aggregates;

public partial class FavoriteSource
{
    public int Id { get; set; }
    public string NewsApiKey { get; set; }
    public string SourceId { get; set; }

    protected FavoriteSource()
    {
        this.NewsApiKey = string.Empty; 
        this.SourceId = string.Empty;
    }

    public FavoriteSource(CreateFavoriteSourceCommand command)
    {
        this.NewsApiKey = command.NewsApiKey;
        this.SourceId = command.SourceId;
    }
    
}