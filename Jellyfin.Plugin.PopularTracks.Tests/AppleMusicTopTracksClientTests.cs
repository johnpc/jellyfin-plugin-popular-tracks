using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Jellyfin.Plugin.PopularTracks.AppleMusic;
using Jellyfin.Plugin.PopularTracks.LastFm;
using NSubstitute;
using Xunit;

namespace Jellyfin.Plugin.PopularTracks.Tests
{
    public class AppleMusicTopTracksClientTests
    {
        private const string Search = "/v1/catalog/us/search?types=artists&limit=5&term=Queen";

        [Fact]
        public async Task TopTracks_ComeFromTheArtistWhoseNameMatches_RankedInOrder()
        {
            var apple = new AppleMusicFixture();
            apple.Bodies[Search] = @"{""results"":{""artists"":{""data"":[
                {""id"":""1"",""attributes"":{""name"":""Queen Tribute""}},
                {""id"":""2"",""attributes"":{""name"":""Queen""}}]}}}";
            apple.Bodies["/v1/catalog/us/artists/2/view/top-songs?limit=100"] = @"{""data"":[
                {""id"":""10"",""attributes"":{""name"":""Bohemian Rhapsody"",""artistName"":""Queen""}},
                {""id"":""11""},
                {""id"":""12"",""attributes"":{""name"":""Under Pressure"",""artistName"":""Queen & David Bowie""}}]}";

            var tracks = await new AppleMusicTopTracksClient(apple.Api()).GetArtistTopTracksAsync("Queen", 500, CancellationToken.None);

            tracks.Should().HaveCount(2, "a song without a name is skipped");
            tracks[0].Key.Should().Be(TrackNormalizer.ToKey("Queen", "Bohemian Rhapsody"));
            tracks[0].Score.Should().BeApproximately(0.5, 1e-9);
            tracks[1].Key.Should().Be(TrackNormalizer.ToKey("Queen", "Under Pressure"), "tracks are keyed under the page's artist");
            tracks[1].Score.Should().BeApproximately(1d / 3d, 1e-9);
        }

        [Fact]
        public void ParseArtistId_IgnoresALeadingThe_SoARealArtistBeatsItsEmptyDuplicate()
        {
            const string Json = @"{""results"":{""artists"":{""data"":[
                {""id"":""real"",""attributes"":{""name"":""The Goo Goo Dolls""}},
                {""id"":""empty"",""attributes"":{""name"":""Goo Goo Dolls""}}]}}}";

            AppleMusicParser.ParseArtistId(Json, "Goo Goo Dolls").Should().Be("real");
        }

        [Theory]
        [InlineData("{}")]
        [InlineData(@"{""results"":{}}")]
        [InlineData(@"{""results"":{""artists"":{""data"":[]}}}")]
        [InlineData(@"{""results"":{""artists"":{""data"":[{""id"":""9"",""attributes"":{""name"":""Other""}}]}}}")]
        public async Task TopTracks_AreEmptyWhenNothingCanBeRead(string searchBody)
        {
            var apple = new AppleMusicFixture();
            apple.Bodies[Search] = searchBody;

            (await new AppleMusicTopTracksClient(apple.Api()).GetArtistTopTracksAsync("Queen", 50, CancellationToken.None)).Should().BeEmpty();
        }

        [Fact]
        public async Task TopTracks_AreEmptyForABlankArtistOrAFailedSearch()
        {
            var client = new AppleMusicTopTracksClient(new AppleMusicFixture().Api());

            (await client.GetArtistTopTracksAsync(" ", 50, CancellationToken.None)).Should().BeEmpty();
            (await client.GetArtistTopTracksAsync("Queen", 50, CancellationToken.None)).Should().BeEmpty();
        }

        [Fact]
        public async Task ConfiguredSource_SwitchesToAppleMusicOnceCredentialsAreSet()
        {
            var configured = false;
            var apple = Substitute.For<IArtistTopTracksSource>();
            var deezer = Substitute.For<IArtistTopTracksSource>();
            var source = new ConfiguredTopTracksSource(() => configured, apple, deezer);

            await source.GetArtistTopTracksAsync("Queen", 5, CancellationToken.None);
            await deezer.Received(1).GetArtistTopTracksAsync("Queen", 5, CancellationToken.None);
            await apple.DidNotReceiveWithAnyArgs().GetArtistTopTracksAsync(default!, default, default);

            configured = true;
            await source.GetArtistTopTracksAsync("Queen", 5, CancellationToken.None);
            await apple.Received(1).GetArtistTopTracksAsync("Queen", 5, CancellationToken.None);
        }
    }
}
