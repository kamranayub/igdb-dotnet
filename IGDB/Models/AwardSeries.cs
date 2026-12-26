using System;

namespace IGDB.Models
{
  public class AwardSeries : ITimestamps, IIdentifier, IHasChecksum
  {
    public IdentitiesOrValues<AwardCeremony> AwardCeremonies { get; set; }
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public string Description { get; set; }
    public long? Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
  }
}
