using System;

namespace IGDB.Models
{
  public class AwardCeremony : ITimestamps, IIdentifier, IHasChecksum
  {
    public IdentitiesOrValues<AwardCategory> AwardCategories { get; set; }
    public IdentityOrValue<AwardSeries> AwardSeries { get; set; }
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public IdentityOrValue<Event> Event { get; set; }
    public long? Id { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
  }
}
