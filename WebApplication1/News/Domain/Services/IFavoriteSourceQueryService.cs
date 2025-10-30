using WebApplication1.News.Domain.Model.Aggregates;
using WebApplication1.News.Domain.Model.Queries;

namespace WebApplication1.News.Domain.Services;

public interface IFavoriteSourceQueryService
{
    Task<FavoriteSource?> Handle(GetFavoriteSourceByIdQuery query);
    Task<IEnumerable<FavoriteSource>> Handle(GetAllFavoriteSourceByNewsApiKeyQuery query);
    Task<FavoriteSource?> Handle(GetFavoriteSourceByNewsApiKeyAndSourceIdQuery query); 
}