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
7. Firebase names (since 2.1.0): Firebase event names stay fixed and the changing values go in parameters, within Firebase's limits (names up to 40 characters, letters, digits and `_`, at most 500 event names). Progression events are named `{status}_{progression01}` (e.g. `Complete_ContentUnlocked`) with parameters `progression2`, `progression3`, `score`. Three-part events `SendAnalyticEvent(name, parameterName, value)` send parameters `parameter` and `parameter_value`.

GameAnalytics gets the app version as its Build on Android and iOS, so its data can be filtered by version. To send the Build typed in GameAnalytics' Settings window instead, turn off `sendAppVersionAsBuild` in `GameAnalyticsConfig` and the «Send Version* (Android, iOS) as build number» option in that window.

`AnalyticsManager.Instance.GetFirebaseInstanceId()` gives the Firebase instance ID. It is empty on the first launch until Firebase answers; later launches use the saved one until Firebase gives a fresh one. `RefreshFirebaseInstanceId()` asks Firebase for a fresh one, for example when the player taps Buy; the current ID stays until the answer comes.

`AnalyticsManager.Instance.GetAppMetricaId()` gives the AppMetrica device ID hash. It is empty on the first launch until AppMetrica answers; later launches use the saved one until AppMetrica answers again.

Firebase allows only one start check at a time. When another script or package is already running one, Analytics tries again after 0.5, 1, 2, 5, 10 and 30 seconds; events sent to Firebase before it is ready are not kept, so let Analytics start first. Other Firebase packages can listen to `AnalyticsManager.OnFirebaseInitialized`. Push notifications are in [noname-oneup-firebase-notification](https://github.com/sajadimn/noname-oneup-firebase-notification), which does not need this package.

## Unity versions
Works on Unity 2021.3 and newer, including Unity 6.7. The SDK versions it installs by default also work on Unity 6.7: GameAnalytics 8.4.0 (8.0.1 does not compile on Unity 6.5 and newer) and Firebase 13.17.1 (Firebase 14 needs Swift Packages for iOS builds). Google's External Dependency Manager is deprecated: add [noname-oneup-dependency-manager](https://github.com/sajadimn/noname-oneup-dependency-manager) to use Unity's External Dependency Manager instead (Unity 2022.3 and newer).

## Changelog
- 2.4.1: compiles for web. Firebase has no web version, so a web build leaves it out with a warning; GameAnalytics and AppMetrica stay as they are. Android and iOS behave as before.
- 2.4.0: the AppMetrica ID is saved on the device, so `GetAppMetricaId()` has it from the second launch before AppMetrica answers. A failed or empty answer is asked again after 2, 5, 10 and 30 seconds.
- 2.3.0: GameAnalytics gets the app version as its Build (`sendAppVersionAsBuild` in `GameAnalyticsConfig`, on by default). Before, a project that did not turn it on in GameAnalytics' own settings sent the fixed `0.1`.
- 2.2.1: Firebase Analytics starts again after a failed start, for example when another package checks Firebase at the same moment. Before, one failed start lost every Firebase event until the next launch.
- 2.2.0: the Firebase instance ID is saved on the device, so `GetFirebaseInstanceId()` has it from the second launch before Firebase starts. A failed or empty answer is asked again after 2, 5, 10 and 30 seconds. `ResetAnalyticsData` clears the saved ID and asks for the new one. New `RefreshFirebaseInstanceId()`.
- 2.1.2: the Firebase code waits for Firebase Analytics, so a project where another package installs Firebase first no longer shows a compile error while installing.
- 2.1.1: default GameAnalytics 8.4.0 and Firebase 13.17.1.
