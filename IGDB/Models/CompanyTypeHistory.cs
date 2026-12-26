using System;

namespace IGDB.Models
{
  public class CompanyTypeHistory : ITimestamps, IIdentifier, IHasChecksum
  {
    public string Checksum { get; set; }
    public IdentityOrValue<Company> Company { get; set; }
    public IdentityOrValue<CompanyType> CompanyType { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public long? Id { get; set; }
    public IdentityOrValue<Company> ParentCompany { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
  }
}
