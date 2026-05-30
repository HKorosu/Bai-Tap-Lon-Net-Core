using System;
using System.ComponentModel.DataAnnotations;

namespace BTLNetCore.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required, MinLength(5)]
        public string Title { get; set; } = string.Empty;

        public string Lyrics { get; set; } = string.Empty;

        public string ThumbnailURL { get; set; } = string.Empty;

        public string MP3Link { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public int SingerId { get; set; }
        public Singer? Singer { get; set; }

        public int ComposerId { get; set; }
        public Composer? Composer { get; set; }

        public int Status { get; set; } = 1; // 1 active, 0 soft-deleted
    }
}