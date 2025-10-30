using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace WebApplication1.News.Domain.Model.Aggregates;

public partial class FavoriteSource : IEntityWithCreatedUpdatedDate
{
    [Column("CreatedAt")]
    public DateTimeOffset? CreatedDate { get; set; }
    [Column("UpdatedAat")]
    public DateTimeOffset? UpdatedDate { get; set; }
}