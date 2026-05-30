using BTLNetCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BTLNetCore.ViewModels
{
    public class SongListViewModel
    {
        public IEnumerable<Song> Songs { get; set; } = Enumerable.Empty<Song>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public string? SearchTerm { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
    }
}