using System;
using System.ComponentModel.DataAnnotations;

namespace UserCardsMVC.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Nickname { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Status { get; set; } = null!;

        public DateTime BirthDate { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime LastLoginAt { get; set; }
    }
}
