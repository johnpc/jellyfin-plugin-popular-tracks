using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.PopularTracks.LastFm;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.PopularTracks.Deezer
{
    /// <summary>
    /// Artist popularity from Deezer's public API: resolve the artist by name, then read its top
    /// tracks. No key, no paid tier. Failures are logged at Warning with the status and the plugin
    /// fails open to Jellyfin's native order (see <c>PopularTracksService</c>).
    /// </summary>
    [ExcludeFromCodeCoverage]
    public sealed class DeezerTopTracksClient : IArtistTopTracksSource
    {
        private const string ApiRoot = "https://api.deezer.com";
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DeezerTopTracksClient> _logger;

        /// <summary>Initializes a new instance of the <see cref="DeezerTopTracksClient"/> class.</summary>
        /// <param name="httpClientFactory">The HTTP client factory (named client "PopularTracks").</param>
        /// <param name="logger">The logger.</param>
        public DeezerTopTracksClient(IHttpClientFactory httpClientFactory, ILogger<DeezerTopTracksClient> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<SimilarTrack>> GetArtistTopTracksAsync(string artist, int limit, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(artist))
            {
                return Array.Empty<SimilarTrack>();
            }

            var search = await GetAsync($"{ApiRoot}/search/artist?limit=1&q={Uri.EscapeDataString(artist)}", cancellationToken).ConfigureAwait(false);
            var id = search == null ? null : DeezerResponseParser.ParseFirstArtistId(search);
            if (id == null)
            {
                return Array.Empty<SimilarTrack>();
            }

            var top = await GetAsync($"{ApiRoot}/artist/{id}/top?limit={Math.Clamp(limit, 1, 100).ToString(CultureInfo.InvariantCulture)}", cancellationToken).ConfigureAwait(false);
            return top == null ? Array.Empty<SimilarTrack>() : DeezerResponseParser.ParseTopTracks(top, artist);
        }

        private async Task<string?> GetAsync(string url, CancellationToken cancellationToken)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("PopularTracks");
                using var response = await client.GetAsync(new Uri(url), cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("PopularTracks: Deezer returned {Status} for {Url}.", (int)response.StatusCode, url);
                    return null;
                }

                return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "PopularTracks: Deezer request failed for {Url}.", url);
                return null;
            }
            catch (TaskCanceledException)
            {
                return null;
            }
        }
    }
}
