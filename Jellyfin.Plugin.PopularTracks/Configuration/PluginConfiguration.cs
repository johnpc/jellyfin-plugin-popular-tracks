using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.PopularTracks.Configuration
{
    /// <summary>
    /// Plugin configuration for PopularTracks.
    /// </summary>
    public class PluginConfiguration : BasePluginConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PluginConfiguration"/> class.
        /// </summary>
        public PluginConfiguration()
        {
            LastFmApiKey = string.Empty;
            Enabled = true;
            CacheTtlHours = 12;
            CollapseDuplicates = true;
            AppleMusicTeamId = string.Empty;
            AppleMusicKeyId = string.Empty;
            AppleMusicPrivateKey = string.Empty;
            AppleMusicStorefront = "us";
        }

        /// <summary>
        /// Gets or sets the Apple Developer team id. With the key id and private key set, the plugin reads
        /// Apple Music instead of Deezer.
        /// </summary>
        public string AppleMusicTeamId { get; set; }

        /// <summary>
        /// Gets or sets the id of the admin's MusicKit private key.
        /// </summary>
        public string AppleMusicKeyId { get; set; }

        /// <summary>
        /// Gets or sets the contents of the MusicKit key's .p8 file. Used only on the server to sign tokens.
        /// </summary>
        public string AppleMusicPrivateKey { get; set; }

        /// <summary>
        /// Gets or sets the two-letter Apple Music storefront to read.
        /// </summary>
        public string AppleMusicStorefront { get; set; }

        /// <summary>
        /// Gets or sets the Last.fm API key used to read artist top-track popularity.
        /// </summary>
        /// <remarks>No longer used: popularity comes from Deezer's public API. Kept so existing configuration files load.</remarks>
        public string LastFmApiKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether PopularTracks re-orders the artist "Popular" list.
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets how long (in hours) a fetched artist top-tracks list is cached before refetch.
        /// </summary>
        public int CacheTtlHours { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to collapse duplicate copies of the same track in
        /// the "Popular" list, showing each song once. Recommended for libraries that hold several
        /// physical copies of a song (e.g. the same track across multiple album rips).
        /// </summary>
        public bool CollapseDuplicates { get; set; }
    }
}
