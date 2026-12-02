## 1.2.6
- Trail scrolls clone Wishbone again (look/icon). Still forced Consumable; right-click and EquipItem are intercepted so SeneaL cannot eat the use.
- Client scrolls ask the dedicated server for the nearest MLZ location instance (client ZoneSystem list is empty).

## 1.2.5
- Trail scroll use shows a rune popup plus map open; miss text explains MLZ never placed the dungeon (not fog of war). Pins use vegvisir-style discovery.

## 1.2.4
- Trail scrolls no longer clone Wishbone (SeneaL ate right-click as equip). Clone Honey, force Consumable, intercept inventory right-click before other UI mods.

## 1.2.3
- Right-click / use trail scrolls actually pings and pins the nearest boss site (Wishbone clones were not detected as our prefab).

## 1.2.2
- TradersExtended: Haldor sell list ignored trail offerings because `price` was 0 (TE disables those rows). Pack sell JSON now uses price 1; plugin swaps the sale for a trail scroll.

## 1.2.1
- Haldor sell button now detects trail offerings even when `m_value` is 0 (vanilla only sells items with a coin value).

## 1.2.0
- Updated default trail offering recipe costs (trophies + biome materials per boss tier).

## 1.1.0
- Register trail offering prep-table recipes when WDB clones are stripped on dedicated (DedServer load Memory).
- Thunderstore package includes WDB items, recipes, and default cfg.

## 1.0.0
- MLZ heroic and EVA boss trail offerings / scrolls (prep table → Haldor → use scroll to ping).
- BepInEx config overrides trail offering recipe costs (per-offering `Item:Amount` lists).
- Thunderstore package includes WDB items/recipes and default cfg (not DLL-only).