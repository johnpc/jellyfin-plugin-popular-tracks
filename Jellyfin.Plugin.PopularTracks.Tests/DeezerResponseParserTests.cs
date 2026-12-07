using FluentAssertions;
using Jellyfin.Plugin.PopularTracks.Deezer;
using Jellyfin.Plugin.PopularTracks.LastFm;
using Xunit;

namespace Jellyfin.Plugin.PopularTracks.Tests
{
    public class DeezerResponseParserTests
    {
        private const string TopJson = @"{""data"":[
            {""id"":1,""title"":""Bohemian Rhapsody (Remastered 2011)"",""title_short"":""Bohemian Rhapsody"",""artist"":{""name"":""Queen""}},
            {""id"":2,""title"":""Don't Stop Me Now"",""artist"":{""name"":""Queen""}},
            {""id"":3,""title"":""""}
        ],""total"":3}";

        [Fact]
        public void ParseTopTracks_KeysUnderTheRequestedArtist_ScoredByRank()
        {
            var tracks = DeezerResponseParser.ParseTopTracks(TopJson, "Queen");

            tracks.Should().HaveCount(2, "a track without a title is skipped");
            tracks[0].Key.Should().Be(TrackNormalizer.ToKey("Queen", "Bohemian Rhapsody"));
            tracks[0].Score.Should().BeApproximately(0.5, 1e-9);
            tracks[1].Score.Should().BeApproximately(1d / 3d, 1e-9);
        }

        [Fact]
        public void ParseFirstArtistId_ReadsTheFirstId()
        {
            DeezerResponseParser.ParseFirstArtistId(@"{""data"":[{""id"":412,""name"":""Queen""},{""id"":1,""name"":""Queen Tribute""}]}").Should().Be(412);
        }

        [Theory]
        [InlineData("")]
        [InlineData("{}")]
        [InlineData(@"{""error"":{""code"":800}}")]
        [InlineData(@"{""data"":[]}")]
        public void Parsers_ReturnNothingForMissingData(string json)
        {
            DeezerResponseParser.ParseTopTracks(json, "Queen").Should().BeEmpty();
            DeezerResponseParser.ParseFirstArtistId(json).Should().BeNull();
        }
    }
}
