using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameShop_Api.Models
{
    public class Booth
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string BoothName { get; set; }
        public decimal PricePerHour { get; set; }
        public bool IsRunning { get; set; } = false;
        public string? SpecialFeatures { get; set; }
        public int? CurrentSessionId { get; set; }

        [ForeignKey(nameof(CurrentSessionId))]
        public Session? CurrentSession { get; set; }

    }

}