using System;

namespace IGDB.Models
{
  public class AwardCategory : ITimestamps, IIdentifier, IHasChecksum
  {
    public IdentityOrValue<AwardCategoryIcon> AwardCategoryIcon { get; set; }
    public IdentityOrValue<AwardCategoryType> AwardCategoryType { get; set; }
    public IdentityOrValue<AwardCeremony> AwardCeremony { get; set; }
    public IdentitiesOrValues<AwardEntry> AwardEntries { get; set; }
    public string Checksum { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public long? Id { get; set; }
    public string Name { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public AwardCategoryVotingType? VotingType { get; set; }
  }

  public enum AwardCategoryVotingType
  {
    Jury = 1,
    Public = 2,
    JuryAndPublic = 3
  }
}
