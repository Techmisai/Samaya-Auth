using System;
using System.ComponentModel.DataAnnotations;

namespace iucs.authentication.domain.Entity
{
    public class SystemInfo
    {
        [Key]
        public int Id { get; set; }   // Always 1

        [Required]
        [MaxLength(20)]
        public string Version { get; set; } = "1.0.0";
    }
}