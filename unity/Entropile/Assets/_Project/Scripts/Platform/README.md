# Entropile.Platform

Unity-facing adapters around the plain-C# services: save path, notifications, analytics sink.
Optional packages switch on through `versionDefines` in the asmdef:

| Package | Define | Without it |
|---|---|---|
| `com.unity.mobile.notifications` | `ENTROPILE_MOBILE_NOTIFICATIONS` | notifications are logged |

IAP stays a fake door (`FakeDoorStore`) until soft launch (concept 9). Unity Analytics / UGS is
wired as an `IAnalyticsSink` once the service account exists; until then events go to the log.
