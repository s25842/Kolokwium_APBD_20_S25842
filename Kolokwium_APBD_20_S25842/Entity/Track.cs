using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_APBD_20_S25842.Entity;

[Table("Tracks")]
public class Track
{
    [Key]
    public int TrackId { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    [Column(TypeName = "dacimal(5,2)")]
    public decimal LengthInKm { get; set; }
    
    public ICollection<Track_Race> Races { get; set; }
}