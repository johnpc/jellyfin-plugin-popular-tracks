using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.PopularTracks.LastFm;

namespace Jellyfin.Plugin.PopularTracks.AppleMusic
{
    /// <summary>Artist popularity from Apple Music: find the artist by name, then read its top songs.</summary>
    public sealed class AppleMusicTopTracksClient : IArtistTopTracksSource
    {
        private readonly AppleMusicApi _api;

        /// <summary>Initializes a new instance of the <see cref="AppleMusicTopTracksClient"/> class.</summary>
        /// <param name="api">The Apple Music API.</param>
        public AppleMusicTopTracksClient(AppleMusicApi api)
        {
            _api = api;
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<SimilarTrack>> GetArtistTopTracksAsync(string artist, int limit, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(artist))
            {
                return Array.Empty<SimilarTrack>();
            }

            var search = await _api.GetCatalogAsync($"search?types=artists&limit=5&term={Uri.EscapeDataString(artist)}", cancellationToken).ConfigureAwait(false);
            var id = search == null ? null : AppleMusicParser.ParseArtistId(search, artist);
            if (id == null)
            {
                return Array.Empty<SimilarTrack>();
            }

            var count = Math.Clamp(limit, 1, 100).ToString(CultureInfo.InvariantCulture);
            var top = await _api.GetCatalogAsync($"artists/{Uri.EscapeDataString(id)}/view/top-songs?limit={count}", cancellationToken).ConfigureAwait(false);
            return top == null ? Array.Empty<SimilarTrack>() : AppleMusicParser.ParseTopSongs(top, artist);
        }
    }
}
