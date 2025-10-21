using System;
using System.ComponentModel.DataAnnotations;

namespace GameShop_Api.Models
{
    public class Session
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;
        public int Hours { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now;

        public DateTime EndTime => StartTime.AddHours(Hours);
        

    }
}
