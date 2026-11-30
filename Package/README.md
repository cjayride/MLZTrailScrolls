# MLZ Trail Scrolls

Craft **trail offerings** at the prep table, sell them to **Haldor** for **trail scrolls**, then **use** a scroll to place a map pin and chat ping toward the nearest matching boss site on your world seed.

**Boss coverage:** MonsterLabZ heroic bosses (requires MLZ content on the world) and Epic Valheim Additions optional bosses (Svartalfar Queen, Hel Demon, Jotunn).

## Install

This package includes:

- `Cjayride.MLZTrailScrolls.dll` — sell/scroll/ping logic and optional recipe cost overrides
- `BepInEx/config/wackysDatabase/` — items and prep-table recipes (merge into your profile)
- `BepInEx/config/cjayride.MLZTrailScrolls.cfg` — default offering costs (editable)

Mod managers (Gale, r2modman, Thunderstore) usually merge the `BepInEx` folder into your profile. Manual install: copy `BepInEx/config` contents into your Valheim `BepInEx/config`.

**Traders Extended:** Haldor must accept each `Cjayride_TrailOffer_*` prefab in your sell list (price `0`). The CJAY pack ships that; standalone servers need those eight entries in `shudnal.TradersExtended.haldor.sell.json`.

**After install:** start the game once (or run `wackydb_reload` with dev commands). VNEI only refreshes its index on a full restart.

## Config

`cjayride.MLZTrailScrolls.cfg` — `[Trail offerings] Cjayride_TrailOffer_*` lines use `Item:Amount` comma lists (`Coins:####` for coin cost). Overrides WDB YAML after load when `Apply trail offering recipe costs` is true.