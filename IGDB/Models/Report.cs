using System;

namespace IGDB.Models
{
  public class Report : ITimestamps, IIdentifier, IHasChecksum
  {
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public IdentityOrValue<EntityType> EntityType { get; set; }
    public long? Id { get; set; }
    public IdentityOrValue<ReportType> ReportType { get; set; }
    public long? SourceItemId { get; set; }
    public long? TargetItemId { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
  }
}
