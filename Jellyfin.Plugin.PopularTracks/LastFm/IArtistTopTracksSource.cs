using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.PopularTracks.LastFm
{
    /// <summary>
    /// An artist's most popular tracks, best first. Implemented over Apple Music
    /// (<see cref="AppleMusic.AppleMusicTopTracksClient"/>) and Deezer's public API
    /// (<see cref="Deezer.DeezerTopTracksClient"/>); Last.fm, the original source, put every method
    /// behind a paid "Pro" tier in late 2026.
    /// </summary>
    public interface IArtistTopTracksSource
    {
        /// <summary>The artist's top tracks with a 0..1 popularity score, best first.</summary>
        /// <param name="artist">The artist name.</param>
        /// <param name="limit">How many to ask for.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Ranked tracks; empty when the artist is unknown or the source is unreachable.</returns>
        Task<IReadOnlyList<SimilarTrack>> GetArtistTopTracksAsync(string artist, int limit, CancellationToken cancellationToken);
    }
}
