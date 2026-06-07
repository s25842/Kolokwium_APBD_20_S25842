using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_APBD_20_S25842.Entity;

[Table("TrackRaces")]
public class Track_Race
{
    [Key]
    public int TrackRaceId { get; set; }
    public int TrackId { get; set; }
    public int RaceId { get; set; }
    public int Laps { get; set; }
    public int? BestTimeInSeconds { get; set; }
    
    public ICollection<Race_Participation> Participations { get; set; }
    [ForeignKey(nameof(TrackId))]
    public Track Track { get; set; }
    [ForeignKey(nameof(RaceId))]
    public Race Race { get; set; }
}