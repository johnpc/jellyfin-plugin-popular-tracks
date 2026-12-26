using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.PopularTracks.LastFm
{
    /// <summary>Reads Apple Music when the admin has entered credentials for it, and Deezer otherwise.</summary>
    public sealed class ConfiguredTopTracksSource : IArtistTopTracksSource
    {
        private readonly Func<bool> _appleMusicConfigured;
        private readonly IArtistTopTracksSource _appleMusic;
        private readonly IArtistTopTracksSource _deezer;

        /// <summary>Initializes a new instance of the <see cref="ConfiguredTopTracksSource"/> class.</summary>
        /// <param name="appleMusicConfigured">Whether Apple Music credentials are currently set.</param>
        /// <param name="appleMusic">The Apple Music source.</param>
        /// <param name="deezer">The Deezer source.</param>
        public ConfiguredTopTracksSource(Func<bool> appleMusicConfigured, IArtistTopTracksSource appleMusic, IArtistTopTracksSource deezer)
        {
            _appleMusicConfigured = appleMusicConfigured;
            _appleMusic = appleMusic;
            _deezer = deezer;
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<SimilarTrack>> GetArtistTopTracksAsync(string artist, int limit, CancellationToken cancellationToken) =>
            (_appleMusicConfigured() ? _appleMusic : _deezer).GetArtistTopTracksAsync(artist, limit, cancellationToken);
    }
}
