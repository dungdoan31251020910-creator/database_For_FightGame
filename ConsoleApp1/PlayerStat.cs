using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ConsoleApp1.Models
{
    internal class PlayerStat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] //cho phep truyen userid tu roblox
        public long Id { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string HeroName { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
