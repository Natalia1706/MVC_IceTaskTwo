using System.ComponentModel.DataAnnotations;

namespace Ice_Task2_MVC_MusicApp.Models
{
    public class Artist
    {
        [Key]
        public int ArtistId { get; set; }

        [MaxLength(50)]
        public required string ArtistName { get; set; }

        [MaxLength(50)]
        public required string RecordLabel { get; set; }

        [MaxLength(20)]
        public required string Country { get; set; }

        public string? ArtistImage { get; set; }

        public List<ArtistSong>? ArtistSongs { get; set; }
    }
}
