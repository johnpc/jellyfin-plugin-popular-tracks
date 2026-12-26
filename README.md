<p align="center">
  <img src=".github/assets/banner.png" alt="PopularTracks — real popularity, not play counts" width="100%" />
</p>

# PopularTracks

> Fixes the artist **"Popular"** track ordering in Jellyfin using real Apple Music or Deezer popularity
> instead of your server's (usually meaningless) local play counts.

On a self-hosted Jellyfin server nobody scrobbles, so `PlayCount` is ~0 for almost everything.
That makes an artist's **"Popular"** row — which the clients build with
`SortBy=PlayCount&SortOrder=Descending` — effectively random. PopularTracks transparently
re-orders that one query by the artist's top songs on Apple Music (with your own key) or
[Deezer](https://developers.deezer.com/api/artist/top) (no key), so the top songs are the songs the world actually plays.

**No client changes.** The clients keep asking for `SortBy=PlayCount`; the server just returns a
better order.

## How it works

1. A dynamically-injected MVC action filter attaches to Jellyfin's `ItemsController.GetItems`
   at startup (approach borrowed from [CrowdMix](https://github.com/johnpc/jellyfin-plugin-crowdmix)).
2. It fires **only** for the artist "Popular" query — audio, `SortBy=PlayCount` descending, scoped
   to an `ArtistIds`/`AlbumArtistIds`. Everything else (library browse, homepage rows, album track
   lists) is left completely untouched.
3. Because Jellyfin applies the request's `Limit` in SQL **before** the plugin sees the result
   (so the native result is just the top-N by garbage PlayCount), the plugin **re-queries the
   artist's full track set**, orders it by that rank, then re-applies the page's
   `StartIndex`/`Limit` itself.
4. Tracks the service doesn't rank fall to the bottom in their original order. Artists unknown to
   it (or any network failure) **fail open** to the native result — you never get an
   empty or broken list.
5. Results are cached per-artist for a configurable TTL, so there's at most one lookup per
   artist per window.

## Install

1. In Jellyfin: **Dashboard → Plugins → Repositories → Add**, URL:
   `https://raw.githubusercontent.com/johnpc/jellyfin-plugin-popular-tracks/main/manifest.json`
2. **Catalog → PopularTracks → Install**, then restart Jellyfin.
3. **Dashboard → Plugins → PopularTracks**: fill in the Apple Music fields
   ([steps](#getting-apple-music-credentials)), or leave them blank to use Deezer.

## Configuration

| Setting | Default | Purpose |
|---|---|---|
| Enabled | on | Turn the re-ordering on/off without uninstalling |
| Cache lifetime (hours) | 12 | How long a fetched artist top-tracks list is reused |
| Apple Music Team ID, Key ID, Private key | blank | Your own credentials; [how to get them](#getting-apple-music-credentials) |
| Apple Music storefront | us | Which country's catalog to read |

### Getting Apple Music credentials

With these set, popularity comes from Apple Music. Without them the plugin uses Deezer. Deezer's public API needs no key, but is reported to be closing in January 2027.

You need a paid [Apple Developer Program](https://developer.apple.com/programs/) membership, signed in
as the Account Holder or an Admin. An Apple Music subscription is not needed. One key works for all of
these plugins ([PopularTracks](https://github.com/johnpc/jellyfin-plugin-popular-tracks),
[CrowdMix](https://github.com/johnpc/jellyfin-plugin-crowdmix),
[CadenceConfig](https://github.com/johnpc/jellyfin-plugin-cadence-config)), so if you already made one,
reuse the same values.

1. **Copy your Team ID.** Open [Membership details](https://developer.apple.com/account#MembershipDetailsCard)
   and copy the 10-character **Team ID**.
2. **Register a Media ID.** Open [Identifiers](https://developer.apple.com/account/resources/identifiers/list),
   click **+**, choose **Media IDs** and click **Continue**. Enter any description (e.g. `Jellyfin`) and an
   identifier such as `media.com.example.jellyfin`. Turn on **MusicKit**, then click **Continue** and
   **Register**.
3. **Create the key.** Open [Keys](https://developer.apple.com/account/resources/authkeys/list), click **+**
   and enter a name. Tick **Media Services**, click **Configure** next to it, choose the Media ID from
   step 2 and click **Save**. Then click **Continue** and **Register**.
4. **Copy the Key ID and download the key.** The 10-character **Key ID** is shown under the key's name.
   Click **Download** to save the `.p8` file. Apple only lets you download it once, so keep a copy
   somewhere safe.
5. **Fill in the plugin settings.** In Jellyfin, open **Dashboard → Plugins → PopularTracks** and enter:

   | Field | Value |
   |---|---|
   | Team ID | From step 1 |
   | Key ID | From step 4 |
   | Private key | Everything in the `.p8` file, including the `BEGIN` and `END` lines (open it in a text editor) |
   | Storefront | The two letters after `music.apple.com/` in your country's Apple Music links, e.g. `us` or `gb` |

6. **Save.** The change applies right away, with no restart.

If it doesn't work, search the Jellyfin log for `Apple Music`. "private key could not be read" means the
`.p8` text is incomplete; status `401` means the Team ID, Key ID and key don't belong together,
or that the key is new: Apple can take a few minutes to accept one everywhere.

The key stays on your Jellyfin server, where it signs short-lived tokens. Apple's own instructions:
[media identifier](https://developer.apple.com/help/account/configure-app-capabilities/create-a-media-identifier-and-private-key/),
[private key](https://developer.apple.com/help/account/keys/create-a-private-key/).

## Development

Built with the standard quality rig — strict build (warnings-as-errors), ≥80% unit coverage,
Reqnroll acceptance tests, CRAP ≤15, and a 250-line-per-file cap, all enforced in CI.

```bash
dotnet build --configuration Release /p:TreatWarningsAsErrors=false
dotnet test  Jellyfin.Plugin.PopularTracks.Tests/Jellyfin.Plugin.PopularTracks.Tests.csproj
```
