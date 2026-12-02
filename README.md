Analytics Unity Package
===

## Description
This package contains the analytics manager for Firebase, GameAnalytics and AppMetrica. Keys stay in your project, never in this package.

## Dependencies
Add this to `Packages/manifest.json` before this package, or it cannot compile:
- [noname-oneup-singleton](https://github.com/sajadimn/noname-oneup-singleton)

## How to use
1. Add this package. It creates the three configs in `Assets/Settings/Analytics/Resources`.
2. Firebase (App, Analytics and Remote Config), GameAnalytics, AppMetrica and the External Dependency Manager install automatically. If that fails, for example with no internet, run `OneUp/Analytics/Install SDKs`.
   A project that already has Firebase imported in `Assets/Firebase` keeps it: the package adds only the missing Firebase packages (for example Remote Config) into that folder at the same version, copying only files that are not there yet.
3. To change SDK versions, edit `Assets/Settings/Analytics/AnalyticsSdkVersionsConfig.asset`, then run `OneUp/Analytics/Update SDKs`. Enter the AppMetrica API key in `AppMetricaAnalyticsConfig` and your GameAnalytics keys in its Settings window. Add Firebase's `google-services.json` and `GoogleService-Info.plist` to your project.
4. Use `AnalyticsManager.Instance`. No prefab or scene object is needed.
5. Ad impression: `AnalyticsManager.Instance.SendAdImpressionEvent(AdType, AdEventData)` once per ad impression, with exactly `ad_platform`, `ad_source`, `ad_unit_name`, `ad_format`, `value` (revenue), `currency`. Firebase and AppMetrica get an `ad_impression` event with these six parameters. GameAnalytics gets `NewAdEvent(Show, AdType, ad_platform, ad_unit_name)` with custom fields `ad_source`, `value`, `currency`. Pass a list of `AnalyticType` to send to some SDKs only, like the other methods. The Ads package's `AdsManager.OnAdImpression` gives the data at the right moment.
6. Since 2.0.0 the old ad event is removed: no `SendAdEvent`, `AdAction` or `AdError`.

Other Firebase packages can listen to `AnalyticsManager.OnFirebaseInitialized`. Push notifications are in [noname-oneup-firebase-notification](https://github.com/sajadimn/noname-oneup-firebase-notification), which does not need this package.
