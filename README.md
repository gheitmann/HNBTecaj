# HNBTecaj 1.1.1.999 for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/news-a-info/info/hnbtecaj
- Original author(s): cane
- Licence: GNU General Public License (per the original extension listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Clean-room 1.39 rebuild of the HNBTecaj Croatian National Bank exchange rate plugin (author cane, version 1.1.1). No original plugin source was available; the rebuild uses the current HNB public EUR exchange-rate API (`https://api.hnb.hr/tecajn-eur/v3`) and a new 1920x1080 Titan skin that reuses the original package's currency flag images.

## Status

| Item | Value |
|---|---|
| Version | 1.1.1.999 |
| Package | `HNBTecaj-1.1.1.999.mpe1` |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | MediaPortal 1.39 x64 loads `HNBTecaj.dll` 1.1.1.999, opens window 16580 on Titan and displays live HNB list 250 / 2026-12-22 (12 currencies, buy/mid/sell) |
| MPE1 probe | Preflight PASS; install/uninstall probe OK |
| Extension GUID | `2186a356-0f11-4e01-ab8a-406948111ae5` (upstream GUID preserved) |

## Behaviour

- On page load fetches HNB EUR rate list JSON and publishes `#HNBTecaj.Date`, `#HNBTecaj.Status` and `<CCY>.Buy/Mid/Sell` properties for AUD, CAD, CZK, DKK, HUF, JPY, NOK, SEK, CHF, GBP, USD and PLN.
- Titan skin shows all rows, currency flags, list date/number and update timestamp; Back/Escape closes the window.
- No configuration required; no background process.
