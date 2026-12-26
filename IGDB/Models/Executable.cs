namespace IGDB.Models
{
  public class Executable : IIdentifier, IHasChecksum
  {
    public string Checksum { get; set; }
    public string FilePath { get; set; }
    public IdentityOrValue<Game> Game { get; set; }
    public long? Id { get; set; }
    public string Name { get; set; }
    public IdentityOrValue<Platform> Platform { get; set; }
    public string Store { get; set; }
  }
}
