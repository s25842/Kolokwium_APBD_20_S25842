using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium_APBD_20_S25842.Entity;

[Table("RaceParticipations")]
[PrimaryKey(nameof(TrackRaceId),nameof(RacerId))]
public class Race_Participation
{
    public int TrackRaceId { get; set; }
    public int RacerId { get; set; }
    public int FinishTimeInSeconds { get; set; }
    public int Position { get; set; }
    [ForeignKey(nameof(RacerId))]
    public Racer Racer { get; set; }
    [ForeignKey(nameof(TrackRaceId))]
    public Track_Race TrackRace { get; set; }
}