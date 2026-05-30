using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace BTLNetCore.ViewModels
{
    public class SongEditViewModel
    {
        public int Id { get; set; }

        [Required, MinLength(5)]
        public string Title { get; set; } = string.Empty;

        public string Lyrics { get; set; } = string.Empty;

        public IFormFile? ThumbnailFile { get; set; }
        public string ThumbnailURL { get; set; } = string.Empty;

        public string MP3Link { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int SingerId { get; set; }

        [Required]
        public int ComposerId { get; set; }
    }
}