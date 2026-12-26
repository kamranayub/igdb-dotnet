using System;

namespace IGDB.Models
{
  public class Event : ITimestamps, IIdentifier, IHasChecksum
  {
    public IdentityOrValue<AwardCeremony> AwardCeremony { get; set; }
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public string Description { get; set; }
    public DateTimeOffset? EndTime { get; set; }
    public IdentityOrValue<EventLogo> EventLogo { get; set; }
    [Obsolete("Never populated by the API. Use EventNetworks instead.")]
    public IdentitiesOrValues<EventNetwork> EventNetwork { get; set; }
    public IdentitiesOrValues<EventNetwork> EventNetworks { get; set; }
    public long? Id { get; set; }
    public IdentitiesOrValues<Game> Games { get; set; }
    public string LiveStreamUrl { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public DateTimeOffset? StartTime { get; set; }
    public string TimeZone { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public IdentitiesOrValues<GameVideo> Videos { get; set; }
  }
}