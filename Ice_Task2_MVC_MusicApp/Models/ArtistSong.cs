using System.ComponentModel.DataAnnotations;

namespace Ice_Task2_MVC_MusicApp.Models
{
    public class ArtistSong
    {
        [Key]
        public int ArtistSongId { get; set; }


        public int? ArtistID { get; set; }
        public int? SongID { get; set; }

        public Artist? Artist { get; set; }
        public Song? Song { get; set; }

        [MaxLength(50)]
        public required  string role { get; set; }
    }
}
