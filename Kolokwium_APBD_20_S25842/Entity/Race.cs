using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_APBD_20_S25842.Entity;

[Table("Races")]
public class Race
{
    [Key]
    public int RaceId { get; set; }
    [MaxLength(50)]
    public string Name { get; set; }
    [MaxLength(100)]
    public string Location { get; set; }
    [Column(TypeName = "date")]
    public DateTime Date { get; set; }
    
    public ICollection<Track_Race> Races { get; set; }
}