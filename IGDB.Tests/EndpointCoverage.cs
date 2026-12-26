using System;
using System.Threading.Tasks;
using IGDB.Models;
using Xunit;

namespace IGDB.Tests
{
  [Collection("/endpoints")]
  public class EndpointCoverage
  {
    IGDBClient _api;

    public EndpointCoverage()
    {
      _api = IGDBClient.CreateWithDefaults(
        Environment.GetEnvironmentVariable("IGDB_CLIENT_ID"),
        Environment.GetEnvironmentVariable("IGDB_CLIENT_SECRET")
      );
    }

    [Fact]
    public Task ShouldReturnAgeRatingContentDescriptionTypes() => AssertReturnsEntities<AgeRatingContentDescriptionType>(IGDBClient.Endpoints.AgeRatingContentDescriptionTypes);

    [Fact]
    public Task ShouldReturnAwardCategories() => AssertReturnsEntities<AwardCategory>(IGDBClient.Endpoints.AwardCategories);

    [Fact]
    public Task ShouldReturnAwardCategoryIcons() => AssertReturnsEntities<AwardCategoryIcon>(IGDBClient.Endpoints.AwardCategoryIcons);

    [Fact]
    public Task ShouldReturnAwardCategoryTypeIcons() => AssertReturnsEntities<AwardCategoryTypeIcon>(IGDBClient.Endpoints.AwardCategoryTypeIcons);

    [Fact]
    public Task ShouldReturnAwardCategoryTypes() => AssertReturnsEntities<AwardCategoryType>(IGDBClient.Endpoints.AwardCategoryTypes);

    [Fact]
    public Task ShouldReturnAwardCeremonies() => AssertReturnsEntities<AwardCeremony>(IGDBClient.Endpoints.AwardCeremonies);

    [Fact]
    public Task ShouldReturnAwardEntries() => AssertReturnsEntities<AwardEntry>(IGDBClient.Endpoints.AwardEntries);

    [Fact]
    public Task ShouldReturnAwardSeries() => AssertReturnsEntities<AwardSeries>(IGDBClient.Endpoints.AwardSeries);

    [Fact]
    public Task ShouldReturnCollectionMembershipTypes() => AssertReturnsEntities<CollectionMembershipType>(IGDBClient.Endpoints.CollectionMembershipTypes);

    [Fact]
    public Task ShouldReturnCollectionMemberships() => AssertReturnsEntities<CollectionMembership>(IGDBClient.Endpoints.CollectionMemberships);

    [Fact]
    public Task ShouldReturnCollectionRelationTypes() => AssertReturnsEntities<CollectionRelationType>(IGDBClient.Endpoints.CollectionRelationTypes);

    [Fact]
    public Task ShouldReturnCollectionRelations() => AssertReturnsEntities<CollectionRelation>(IGDBClient.Endpoints.CollectionRelations);

    [Fact]
    public Task ShouldReturnCollectionTypes() => AssertReturnsEntities<CollectionType>(IGDBClient.Endpoints.CollectionTypes);

    [Fact]
    public Task ShouldReturnCompanySizes() => AssertReturnsEntities<CompanySize>(IGDBClient.Endpoints.CompanySizes);

    [Fact]
    public Task ShouldReturnCompanyStatuses() => AssertReturnsEntities<CompanyStatus>(IGDBClient.Endpoints.CompanyStatus);

    [Fact]
    public Task ShouldReturnCompanyTypeHistories() => AssertReturnsEntities<CompanyTypeHistory>(IGDBClient.Endpoints.CompanyTypeHistories);

    [Fact]
    public Task ShouldReturnCompanyTypes() => AssertReturnsEntities<CompanyType>(IGDBClient.Endpoints.CompanyTypes);

    [Fact]
    public Task ShouldReturnEntityTypes() => AssertReturnsEntities<EntityType>(IGDBClient.Endpoints.EntityTypes);

    [Fact]
    public Task ShouldReturnEventLogos() => AssertReturnsEntities<EventLogo>(IGDBClient.Endpoints.EventLogos);

    [Fact]
    public Task ShouldReturnEventNetworks() => AssertReturnsEntities<EventNetwork>(IGDBClient.Endpoints.EventNetworks);

    [Fact]
    public Task ShouldReturnEvents() => AssertReturnsEntities<Event>(IGDBClient.Endpoints.Events);

    [Fact]
    public Task ShouldReturnExecutables() => AssertReturnsEntities<Executable>(IGDBClient.Endpoints.Executables);

    [Fact]
    public Task ShouldReturnGameLocalizations() => AssertReturnsEntities<GameLocalization>(IGDBClient.Endpoints.GameLocalizations);

    [Fact]
    public Task ShouldReturnLanguageSupportTypes() => AssertReturnsEntities<LanguageSupportType>(IGDBClient.Endpoints.LanguageSupportTypes);

    [Fact]
    public Task ShouldReturnLanguageSupports() => AssertReturnsEntities<LanguageSupport>(IGDBClient.Endpoints.LanguageSupports);

    [Fact]
    public Task ShouldReturnLanguages() => AssertReturnsEntities<Language>(IGDBClient.Endpoints.Languages);

    [Fact]
    public Task ShouldReturnLogos() => AssertReturnsEntities<Logo>(IGDBClient.Endpoints.Logos);

    [Fact]
    public Task ShouldReturnNetworkTypes() => AssertReturnsEntities<NetworkType>(IGDBClient.Endpoints.NetworkTypes);

    [Fact]
    public Task ShouldReturnRegions() => AssertReturnsEntities<Region>(IGDBClient.Endpoints.Regions);

    [Fact]
    public Task ShouldReturnReleaseDateStatuses() => AssertReturnsEntities<ReleaseDateStatus>(IGDBClient.Endpoints.ReleaseDateStatuses);

    [Fact]
    public Task ShouldReturnReportTypes() => AssertReturnsEntities<ReportType>(IGDBClient.Endpoints.ReportTypes);

    [Fact]
    public Task ShouldReturnReports() => AssertReturnsEntities<Report>(IGDBClient.Endpoints.Reports);

    [Fact]
    public async Task ShouldReturnAwardCategoryVotingType()
    {
      var categories = await _api.QueryAsync<AwardCategory>(
        IGDBClient.Endpoints.AwardCategories, "fields voting_type; where voting_type = 3; limit 1;");

      Assert.NotEmpty(categories);
      Assert.Equal(AwardCategoryVotingType.JuryAndPublic, categories[0].VotingType);
    }

    [Fact]
    public async Task ShouldReturnGameWithExpandedAwardEntriesAndExecutables()
    {
      var games = await _api.QueryAsync<Game>(
        IGDBClient.Endpoints.Games,
        "fields award_entries.*,executables.*; where award_entries != null & executables != null; limit 1;");

      Assert.NotEmpty(games);
      Assert.NotNull(games[0].AwardEntries.Values[0].AwardCategory.Id);
      Assert.NotNull(games[0].Executables.Values[0].Name);
    }

    [Fact]
    public async Task ShouldReturnCompanyWithExpandedSizeAndTypeHistories()
    {
      var companies = await _api.QueryAsync<Company>(
        IGDBClient.Endpoints.Companies,
        "fields company_size.*,company_type_histories.*; where company_size != null & company_type_histories != null; limit 1;");

      Assert.NotEmpty(companies);
      Assert.NotNull(companies[0].CompanySize.Value.Name);
      Assert.NotNull(companies[0].CompanyTypeHistories.Values[0].CompanyType.Id);
    }

    [Fact]
    public async Task ShouldReturnEventWithExpandedAwardCeremony()
    {
      var events = await _api.QueryAsync<Event>(
        IGDBClient.Endpoints.Events, "fields award_ceremony.*; where award_ceremony != null; limit 1;");

      Assert.NotEmpty(events);
      Assert.NotNull(events[0].AwardCeremony.Value.AwardSeries.Id);
    }

    [Fact]
    public async Task ShouldReturnEventWithExpandedEventNetworks()
    {
      var events = await _api.QueryAsync<Event>(
        IGDBClient.Endpoints.Events, "fields event_networks.*; where event_networks != null; limit 1;");

      Assert.NotEmpty(events);
      Assert.NotNull(events[0].EventNetworks.Values[0].Url);
    }

    [Fact]
    public async Task ShouldReturnAgeRatingContentDescriptionWithExpandedType()
    {
      var descriptions = await _api.QueryAsync<AgeRatingContentDescriptionV2>(
        IGDBClient.Endpoints.AgeRatingContentDescriptionsV2,
        "fields description_type.*; where description_type != null; limit 1;");

      Assert.NotEmpty(descriptions);
      Assert.NotNull(descriptions[0].DescriptionType.Value.Name);
    }

    private async Task AssertReturnsEntities<T>(string endpoint) where T : IIdentifier, IHasChecksum
    {
      var entities = await _api.QueryAsync<T>(endpoint, "fields *; limit 10;");

      Assert.NotEmpty(entities);
      Assert.All(entities, entity =>
      {
        Assert.NotNull(entity.Id);
        Assert.NotNull(entity.Checksum);
      });
    }
  }
}
