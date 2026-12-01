using System.ComponentModel.DataAnnotations.Schema;

namespace MovieApp.Web.Models;

public class Movie : IMovieItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime AddedOn { get; set; } = DateTime.Now;
    public MovieContent? Content { get; set; }
    public bool ShowThumbnail { get; set; } = false;
    public Guid? ThumbnailBlobId { get; set; }
    public TimeSpan? PausedAt { get; set; } = null;
    public TimeSpan? IntroStart { get; set; } = null;
    public TimeSpan? IntroEnd { get; set; } = null;
    public DateTime? LastPlayed
    {
        get;
        set
        {
            field = value;
            TotalPlays++;
        }
    }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int TotalPlays { get; set; }
    public ICollection<MovieCollection> Collections { get; set; } = new HashSet<MovieCollection>();
    [NotMapped]
    public string Name => Title;
}
