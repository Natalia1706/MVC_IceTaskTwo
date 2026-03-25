using System.ComponentModel.DataAnnotations;

namespace Ice_Task2_MVC_MusicApp.Models
{
    public class Song
    {
        [Key]
        public int SongId { get; set; }

        [MaxLength(50)]
        public required string SongTitle { get; set; }

        [MaxLength(50)]
        public required string SongGenre { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public required DateTime ReleaseDate { get; set; }

        public List<ArtistSong>? ArtistSongs { get; set; }
    }
}
