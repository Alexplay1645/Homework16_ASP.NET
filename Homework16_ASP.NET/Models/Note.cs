using System;
using System.ComponentModel.DataAnnotations;

namespace Homework16_ASP.NET.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string OwnerId { get; set; }
        public ApplicationUser Owner { get; set; }
    }
}
