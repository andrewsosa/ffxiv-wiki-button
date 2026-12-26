using Dalamud.Game;
using Dalamud.Game.Gui.ContextMenu;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace WikiButton;

public sealed class Plugin : IDalamudPlugin
{
    private const string WikiBaseUrl = "https://ffxiv.consolegameswiki.com/wiki/";

    private readonly IContextMenu contextMenu;
    private readonly IGameGui gameGui;
    private readonly IPluginLog log;

    public Plugin(IContextMenu contextMenu, IGameGui gameGui, IPluginLog log)
    {
        this.contextMenu = contextMenu;
        this.gameGui = gameGui;
        this.log = log;

        contextMenu.OnMenuOpened += OnMenuOpened;
    }

    public void Dispose() => contextMenu.OnMenuOpened -= OnMenuOpened;

    private void OnMenuOpened(IMenuOpenedArgs args)
    {
        var itemId = GetItemId(args);
        if (itemId == 0) return;

        // The wiki is English, so look up the English name whatever the client language is.
        var name = ItemUtil.GetItemName(itemId, false, ClientLanguage.English).ExtractText();
        if (string.IsNullOrWhiteSpace(name)) return;

        args.AddMenuItem(new MenuItem
        {
            Name = "Open on wiki",
            PrefixChar = 'W',
            OnClicked = _ => OpenWiki(name),
        });
    }

    private unsafe uint GetItemId(IMenuOpenedArgs args)
    {
        if (args.Target is MenuTargetInventory inventory)
            return inventory.TargetItem?.ItemId ?? 0;

        // Other menus don't carry the item, so read it from whichever UI opened them.
        switch (args.AddonName)
        {
            case "ChatLog":
                // Player names in chat share this addon; don't offer a previously clicked item for them.
                if (args.Target is MenuTargetDefault { TargetName.Length: > 0 }) return 0;
                return AgentChatLog.Instance()->ContextItemId;

            case "RecipeNote":
                return AgentRecipeNote.Instance()->ContextMenuResultItemId;

            case "ItemSearch":
            case "RecipeTree":
            case "RecipeMaterialList":
                return (uint)gameGui.HoveredItem;

            default:
                return 0;
        }
    }

    private void OpenWiki(string name)
    {
        var url = WikiBaseUrl + Uri.EscapeDataString(name.Replace(' ', '_'));
        try
        {
            Util.OpenLink(url);
        }
        catch (Exception ex)
        {
            log.Error(ex, "Could not open {Url}", url);
        }
    }
}
