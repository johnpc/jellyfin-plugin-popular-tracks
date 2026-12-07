using System.Collections.Generic;
using System.Text.Json;
using Jellyfin.Plugin.PopularTracks.LastFm;

namespace Jellyfin.Plugin.PopularTracks.Deezer
{
    /// <summary>Pure parsing of Deezer's public JSON (lists live under <c>data</c>).</summary>
    public static class DeezerResponseParser
    {
        /// <summary>The id of the first artist in a <c>/search/artist</c> response, or null.</summary>
        /// <param name="json">The response body.</param>
        /// <returns>The Deezer artist id, or null when nothing was found.</returns>
        public static long? ParseFirstArtistId(string json)
        {
            foreach (var element in DataArray(json))
            {
                if (element.TryGetProperty("id", out var id) && id.TryGetInt64(out var value))
                {
                    return value;
                }
            }

            return null;
        }

        /// <summary>
        /// Tracks of an <c>/artist/{id}/top</c> response, keyed under the REQUESTED artist (the page being
        /// ranked), scored by position: 1/(1+rank) — the same curve the Last.fm parser used.
        /// </summary>
        /// <param name="json">The response body.</param>
        /// <param name="artist">The artist whose page is being ranked.</param>
        /// <returns>Ranked tracks, best first.</returns>
        public static IReadOnlyList<SimilarTrack> ParseTopTracks(string json, string artist)
        {
            var results = new List<SimilarTrack>();
            var rank = 0;
            foreach (var element in DataArray(json))
            {
                var title = ReadString(element, "title_short");
                if (title.Length == 0)
                {
                    title = ReadString(element, "title");
                }

                if (title.Length == 0)
                {
                    continue;
                }

                rank++;
                results.Add(new SimilarTrack(TrackNormalizer.ToKey(artist, title), 1d / (1d + rank)));
            }

            return results;
        }

        private static IEnumerable<JsonElement> DataArray(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                yield break;
            }

            using var document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            {
                yield break;
            }

            foreach (var element in data.EnumerateArray())
            {
                yield return element;
            }
        }

        private static string ReadString(JsonElement element, string property)
        {
            return element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? string.Empty
                : string.Empty;
        }
    }
}
