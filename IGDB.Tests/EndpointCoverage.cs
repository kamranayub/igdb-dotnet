using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

    /// <summary>
    /// Every constant in <see cref="IGDBClient.Endpoints" /> needs an entry here, or its test case fails.
    /// </summary>
    private static readonly Dictionary<string, Func<IGDBClient, Task>> Checks = new Dictionary<string, Func<IGDBClient, Task>>
    {
      { IGDBClient.Endpoints.AgeRating, api => AssertReturnsEntities<AgeRating>(api, IGDBClient.Endpoints.AgeRating) },
      { IGDBClient.Endpoints.AgeRatingCategories, api => AssertReturnsEntities<AgeRatingCategory>(api, IGDBClient.Endpoints.AgeRatingCategories) },
      { IGDBClient.Endpoints.AgeRatingContentDescriptionTypes, api => AssertReturnsEntities<AgeRatingContentDescriptionType>(api, IGDBClient.Endpoints.AgeRatingContentDescriptionTypes) },
      { IGDBClient.Endpoints.AgeRatingContentDescriptionsV2, api => AssertReturnsEntities<AgeRatingContentDescriptionV2>(api, IGDBClient.Endpoints.AgeRatingContentDescriptionsV2) },
      { IGDBClient.Endpoints.AgeRatingOrganizations, api => AssertReturnsEntities<AgeRatingOrganization>(api, IGDBClient.Endpoints.AgeRatingOrganizations) },
      { IGDBClient.Endpoints.AlternativeNames, api => AssertReturnsEntities<AlternativeName>(api, IGDBClient.Endpoints.AlternativeNames) },
      { IGDBClient.Endpoints.Artworks, api => AssertReturnsEntities<Artwork>(api, IGDBClient.Endpoints.Artworks) },
      { IGDBClient.Endpoints.ArtworkTypes, api => AssertReturnsEntities<ArtworkType>(api, IGDBClient.Endpoints.ArtworkTypes) },
      { IGDBClient.Endpoints.AwardCategories, api => AssertReturnsEntities<AwardCategory>(api, IGDBClient.Endpoints.AwardCategories) },
      { IGDBClient.Endpoints.AwardCategoryIcons, api => AssertReturnsEntities<AwardCategoryIcon>(api, IGDBClient.Endpoints.AwardCategoryIcons) },
      { IGDBClient.Endpoints.AwardCategoryTypeIcons, api => AssertReturnsEntities<AwardCategoryTypeIcon>(api, IGDBClient.Endpoints.AwardCategoryTypeIcons) },
      { IGDBClient.Endpoints.AwardCategoryTypes, api => AssertReturnsEntities<AwardCategoryType>(api, IGDBClient.Endpoints.AwardCategoryTypes) },
      { IGDBClient.Endpoints.AwardCeremonies, api => AssertReturnsEntities<AwardCeremony>(api, IGDBClient.Endpoints.AwardCeremonies) },
      { IGDBClient.Endpoints.AwardEntries, api => AssertReturnsEntities<AwardEntry>(api, IGDBClient.Endpoints.AwardEntries) },
      { IGDBClient.Endpoints.AwardSeries, api => AssertReturnsEntities<AwardSeries>(api, IGDBClient.Endpoints.AwardSeries) },
      { IGDBClient.Endpoints.Characters, api => AssertReturnsEntities<Character>(api, IGDBClient.Endpoints.Characters) },
      { IGDBClient.Endpoints.CharacterGenders, api => AssertReturnsEntities<CharacterGender>(api, IGDBClient.Endpoints.CharacterGenders) },
      { IGDBClient.Endpoints.CharacterMugShots, api => AssertReturnsEntities<CharacterMugShot>(api, IGDBClient.Endpoints.CharacterMugShots) },
      { IGDBClient.Endpoints.CharacterSpecies, api => AssertReturnsEntities<CharacterSpecies>(api, IGDBClient.Endpoints.CharacterSpecies) },
      { IGDBClient.Endpoints.CollectionMembershipTypes, api => AssertReturnsEntities<CollectionMembershipType>(api, IGDBClient.Endpoints.CollectionMembershipTypes) },
      { IGDBClient.Endpoints.CollectionMemberships, api => AssertReturnsEntities<CollectionMembership>(api, IGDBClient.Endpoints.CollectionMemberships) },
      { IGDBClient.Endpoints.CollectionRelationTypes, api => AssertReturnsEntities<CollectionRelationType>(api, IGDBClient.Endpoints.CollectionRelationTypes) },
      { IGDBClient.Endpoints.CollectionRelations, api => AssertReturnsEntities<CollectionRelation>(api, IGDBClient.Endpoints.CollectionRelations) },
      { IGDBClient.Endpoints.CollectionTypes, api => AssertReturnsEntities<CollectionType>(api, IGDBClient.Endpoints.CollectionTypes) },
      { IGDBClient.Endpoints.Collections, api => AssertReturnsEntities<Collection>(api, IGDBClient.Endpoints.Collections) },
      { IGDBClient.Endpoints.Companies, api => AssertReturnsEntities<Company>(api, IGDBClient.Endpoints.Companies) },
      { IGDBClient.Endpoints.CompanySizes, api => AssertReturnsEntities<CompanySize>(api, IGDBClient.Endpoints.CompanySizes) },
      { IGDBClient.Endpoints.CompanyStatus, api => AssertReturnsEntities<CompanyStatus>(api, IGDBClient.Endpoints.CompanyStatus) },
      { IGDBClient.Endpoints.CompanyTypeHistories, api => AssertReturnsEntities<CompanyTypeHistory>(api, IGDBClient.Endpoints.CompanyTypeHistories) },
      { IGDBClient.Endpoints.CompanyTypes, api => AssertReturnsEntities<CompanyType>(api, IGDBClient.Endpoints.CompanyTypes) },
      { IGDBClient.Endpoints.CompanyWebsites, api => AssertReturnsEntities<CompanyWebsite>(api, IGDBClient.Endpoints.CompanyWebsites) },
      { IGDBClient.Endpoints.CompanyLogos, api => AssertReturnsEntities<CompanyLogo>(api, IGDBClient.Endpoints.CompanyLogos) },
      { IGDBClient.Endpoints.Covers, api => AssertReturnsEntities<Cover>(api, IGDBClient.Endpoints.Covers) },
      { IGDBClient.Endpoints.DateFormats, api => AssertReturnsEntities<DateFormat>(api, IGDBClient.Endpoints.DateFormats) },
      { IGDBClient.Endpoints.EntityTypes, api => AssertReturnsEntities<EntityType>(api, IGDBClient.Endpoints.EntityTypes) },
      { IGDBClient.Endpoints.EventLogos, api => AssertReturnsEntities<EventLogo>(api, IGDBClient.Endpoints.EventLogos) },
      { IGDBClient.Endpoints.EventNetworks, api => AssertReturnsEntities<EventNetwork>(api, IGDBClient.Endpoints.EventNetworks) },
      { IGDBClient.Endpoints.Events, api => AssertReturnsEntities<Event>(api, IGDBClient.Endpoints.Events) },
      { IGDBClient.Endpoints.Executables, api => AssertReturnsEntities<Executable>(api, IGDBClient.Endpoints.Executables) },
      { IGDBClient.Endpoints.ExternalGames, api => AssertReturnsEntities<ExternalGame>(api, IGDBClient.Endpoints.ExternalGames) },
      { IGDBClient.Endpoints.ExternalGameSources, api => AssertReturnsEntities<ExternalGameSource>(api, IGDBClient.Endpoints.ExternalGameSources) },
      { IGDBClient.Endpoints.Franchies, api => AssertReturnsEntities<Franchise>(api, IGDBClient.Endpoints.Franchies) },
      { IGDBClient.Endpoints.GameLocalizations, api => AssertReturnsEntities<GameLocalization>(api, IGDBClient.Endpoints.GameLocalizations) },
      { IGDBClient.Endpoints.Games, api => AssertReturnsEntities<Game>(api, IGDBClient.Endpoints.Games) },
      { IGDBClient.Endpoints.GameEngines, api => AssertReturnsEntities<GameEngine>(api, IGDBClient.Endpoints.GameEngines) },
      { IGDBClient.Endpoints.GameEngineLogos, api => AssertReturnsEntities<GameEngineLogo>(api, IGDBClient.Endpoints.GameEngineLogos) },
      { IGDBClient.Endpoints.GameVersions, api => AssertReturnsEntities<GameVersion>(api, IGDBClient.Endpoints.GameVersions) },
      { IGDBClient.Endpoints.GameModes, api => AssertReturnsEntities<GameMode>(api, IGDBClient.Endpoints.GameModes) },
      { IGDBClient.Endpoints.GameReleaseFormats, api => AssertReturnsEntities<GameReleaseFormat>(api, IGDBClient.Endpoints.GameReleaseFormats) },
      { IGDBClient.Endpoints.GameStatuses, api => AssertReturnsEntities<GameStatus>(api, IGDBClient.Endpoints.GameStatuses) },
      { IGDBClient.Endpoints.GameTimeToBeats, api => AssertReturnsEntities<GameTimeToBeat>(api, IGDBClient.Endpoints.GameTimeToBeats) },
      { IGDBClient.Endpoints.GameTypes, api => AssertReturnsEntities<GameType>(api, IGDBClient.Endpoints.GameTypes) },
      { IGDBClient.Endpoints.GameVersionFeatures, api => AssertReturnsEntities<GameVersionFeature>(api, IGDBClient.Endpoints.GameVersionFeatures) },
      { IGDBClient.Endpoints.GameVersionFeatureValues, api => AssertReturnsEntities<GameVersionFeatureValue>(api, IGDBClient.Endpoints.GameVersionFeatureValues) },
      { IGDBClient.Endpoints.GameVideos, api => AssertReturnsEntities<GameVideo>(api, IGDBClient.Endpoints.GameVideos) },
      { IGDBClient.Endpoints.Genres, api => AssertReturnsEntities<Genre>(api, IGDBClient.Endpoints.Genres) },
      { IGDBClient.Endpoints.ImageTypes, api => AssertReturnsEntities<ImageType>(api, IGDBClient.Endpoints.ImageTypes) },
      { IGDBClient.Endpoints.InvolvedCompanies, api => AssertReturnsEntities<InvolvedCompany>(api, IGDBClient.Endpoints.InvolvedCompanies) },
      { IGDBClient.Endpoints.Keywords, api => AssertReturnsEntities<Keyword>(api, IGDBClient.Endpoints.Keywords) },
      { IGDBClient.Endpoints.LanguageSupportTypes, api => AssertReturnsEntities<LanguageSupportType>(api, IGDBClient.Endpoints.LanguageSupportTypes) },
      { IGDBClient.Endpoints.LanguageSupports, api => AssertReturnsEntities<LanguageSupport>(api, IGDBClient.Endpoints.LanguageSupports) },
      { IGDBClient.Endpoints.Languages, api => AssertReturnsEntities<Language>(api, IGDBClient.Endpoints.Languages) },
      { IGDBClient.Endpoints.Logos, api => AssertReturnsEntities<Logo>(api, IGDBClient.Endpoints.Logos) },
      { IGDBClient.Endpoints.MultiplayerModes, api => AssertReturnsEntities<MultiplayerMode>(api, IGDBClient.Endpoints.MultiplayerModes) },
      { IGDBClient.Endpoints.NetworkTypes, api => AssertReturnsEntities<NetworkType>(api, IGDBClient.Endpoints.NetworkTypes) },
      { IGDBClient.Endpoints.Platforms, api => AssertReturnsEntities<Platform>(api, IGDBClient.Endpoints.Platforms) },
      { IGDBClient.Endpoints.PlatformFamilies, api => AssertReturnsEntities<PlatformFamily>(api, IGDBClient.Endpoints.PlatformFamilies) },
      { IGDBClient.Endpoints.PlatformLogos, api => AssertReturnsEntities<PlatformLogo>(api, IGDBClient.Endpoints.PlatformLogos) },
      { IGDBClient.Endpoints.PlatformTypes, api => AssertReturnsEntities<PlatformType>(api, IGDBClient.Endpoints.PlatformTypes) },
      { IGDBClient.Endpoints.PlatformVersions, api => AssertReturnsEntities<PlatformVersion>(api, IGDBClient.Endpoints.PlatformVersions) },
      { IGDBClient.Endpoints.PlatformVersionCompanies, api => AssertReturnsEntities<PlatformVersionCompany>(api, IGDBClient.Endpoints.PlatformVersionCompanies) },
      { IGDBClient.Endpoints.PlatformVersionReleaseDates, api => AssertReturnsEntities<PlatformVersionReleaseDate>(api, IGDBClient.Endpoints.PlatformVersionReleaseDates) },
      { IGDBClient.Endpoints.PlatformWebsites, api => AssertReturnsEntities<PlatformWebsite>(api, IGDBClient.Endpoints.PlatformWebsites) },
      { IGDBClient.Endpoints.PlayerPerspectives, api => AssertReturnsEntities<PlayerPerspective>(api, IGDBClient.Endpoints.PlayerPerspectives) },
      { IGDBClient.Endpoints.PopularityPrimitives, api => AssertReturnsEntities<PopularityPrimitive>(api, IGDBClient.Endpoints.PopularityPrimitives) },
      { IGDBClient.Endpoints.PopularityTypes, api => AssertReturnsEntities<PopularityType>(api, IGDBClient.Endpoints.PopularityTypes) },
      { IGDBClient.Endpoints.Regions, api => AssertReturnsEntities<Region>(api, IGDBClient.Endpoints.Regions) },
      { IGDBClient.Endpoints.ReleaseDateStatuses, api => AssertReturnsEntities<ReleaseDateStatus>(api, IGDBClient.Endpoints.ReleaseDateStatuses) },
      { IGDBClient.Endpoints.ReleaseDates, api => AssertReturnsEntities<ReleaseDate>(api, IGDBClient.Endpoints.ReleaseDates) },
      { IGDBClient.Endpoints.ReleaseDateRegions, api => AssertReturnsEntities<ReleaseDateRegion>(api, IGDBClient.Endpoints.ReleaseDateRegions) },
      { IGDBClient.Endpoints.ReportTypes, api => AssertReturnsEntities<ReportType>(api, IGDBClient.Endpoints.ReportTypes) },
      { IGDBClient.Endpoints.Reports, api => AssertReturnsEntities<Report>(api, IGDBClient.Endpoints.Reports) },
      { IGDBClient.Endpoints.Screenshots, api => AssertReturnsEntities<Screenshot>(api, IGDBClient.Endpoints.Screenshots) },
      { IGDBClient.Endpoints.Search, AssertReturnsSearchResults },
      { IGDBClient.Endpoints.Themes, api => AssertReturnsEntities<Theme>(api, IGDBClient.Endpoints.Themes) },
      { IGDBClient.Endpoints.Websites, api => AssertReturnsEntities<Website>(api, IGDBClient.Endpoints.Websites) },
      { IGDBClient.Endpoints.WebsiteTypes, api => AssertReturnsEntities<WebsiteType>(api, IGDBClient.Endpoints.WebsiteTypes) },
    };

    public static IEnumerable<object[]> AllEndpoints =>
      typeof(IGDBClient.Endpoints)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral)
        .Select(field => new object[] { (string)field.GetRawConstantValue() });

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task ShouldReturnEntities(string endpoint)
    {
      Assert.True(Checks.TryGetValue(endpoint, out var check), $"Add '{endpoint}' to {nameof(Checks)}.");

      await check(_api);
    }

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

    [Fact]
    public async Task ShouldReturnPlatformWebsiteWithExpandedType()
    {
      var websites = await _api.QueryAsync<PlatformWebsite>(
        IGDBClient.Endpoints.PlatformWebsites, "fields type.*; where type != null; limit 1;");

      Assert.NotEmpty(websites);
      Assert.NotNull(websites[0].Type.Value.Type);
    }

    [Fact]
    public async Task ShouldReturnAgeRatingOrganizationTimestamps()
    {
      var organizations = await _api.QueryAsync<AgeRatingOrganization>(
        IGDBClient.Endpoints.AgeRatingOrganizations, "fields *; limit 1;");

      Assert.NotEmpty(organizations);
      Assert.NotNull(organizations[0].CreatedAt);
      Assert.NotNull(organizations[0].UpdatedAt);
    }

    // Search results don't include a checksum
    private static async Task AssertReturnsSearchResults(IGDBClient api)
    {
      var results = await api.QueryAsync<Search>(IGDBClient.Endpoints.Search, "fields *; limit 10;");

      Assert.NotEmpty(results);
      Assert.All(results, result =>
      {
        Assert.NotNull(result.Id);
        Assert.NotNull(result.Name);
      });
    }

    private static async Task AssertReturnsEntities<T>(IGDBClient api, string endpoint) where T : IIdentifier
    {
      var entities = await api.QueryAsync<T>(endpoint, "fields *; limit 10;");

      Assert.NotEmpty(entities);
      Assert.All(entities, entity =>
      {
        Assert.NotNull(entity.Id);
        // Not every endpoint returns a checksum
        if (entity is IHasChecksum hasChecksum) Assert.NotNull(hasChecksum.Checksum);
      });
    }
  }
}
