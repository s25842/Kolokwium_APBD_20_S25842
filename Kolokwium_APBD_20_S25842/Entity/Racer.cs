using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_APBD_20_S25842.Entity;

[Table("Racers")]
public class Racer
{
    [Key]
    public int RacerId { get; set; }
    [MaxLength(50)]
    public string FirstName { get; set; }
    [MaxLength(100)]
    public string LastName { get; set; }
    
    public ICollection<Race_Participation> Participations { get; set; }
}