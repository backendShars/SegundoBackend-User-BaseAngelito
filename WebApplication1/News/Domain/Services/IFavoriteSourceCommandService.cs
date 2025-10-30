using WebApplication1.News.Domain.Model.Aggregates;
using WebApplication1.News.Domain.Model.Commands;

namespace WebApplication1.News.Domain.Services;

public interface IFavoriteSourceCommandService
{
    Task<FavoriteSource?> Handle(CreateFavoriteSourceCommand command);
}