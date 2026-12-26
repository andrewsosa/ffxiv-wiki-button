# ffxiv-wiki-button

Dalamud plugin that adds **Open on wiki** to item context menus, opening the item's page on [ffxiv.consolegameswiki.com](https://ffxiv.consolegameswiki.com/wiki/).

## Build / load
1. Requires the .NET 10 SDK and a Dalamud dev install (`%APPDATA%\XIVLauncher\addon\Hooks\dev`).
2. `dotnet build WikiButton -c Release`
3. In game: `/xlsettings` > Experimental > Dev Plugin Locations > add `WikiButton\bin\Release\WikiButton.dll`.

## Where it appears
Inventory-style item menus, item links in chat, the Crafting Log, recipe tree / material list, and market board search.
