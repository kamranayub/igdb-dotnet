using System;

namespace IGDB.Models
{
  public class AwardEntry : ITimestamps, IIdentifier, IHasChecksum
  {
    public IdentityOrValue<AwardCategory> AwardCategory { get; set; }
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public IdentityOrValue<Game> Game { get; set; }
    public long? Id { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public bool? Winner { get; set; }
  }
}
