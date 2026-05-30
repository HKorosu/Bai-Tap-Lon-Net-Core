using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BTLNetCore.Models
{
    public class Composer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Biography { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public ICollection<Song> Songs { get; set; } = new List<Song>();
    }
}