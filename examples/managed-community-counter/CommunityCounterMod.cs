using System.Text.Json;
using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class CommunityCounterMod : IWorkshopMod
{
    private const string Summary = "社区收藏品每件 5 元。购买后可以在独立的库存窗口查看数量。";
    private bool ready;
    private bool inventoryOpen;
    private int quantity;

    public WorkshopModDefinition Describe() => new(
        "community_counter", "社区售货台", "在独立的社区存档购买收藏品并查看库存。", true,
        new[] { "mode_start", "mode_select", WorkshopHost.ResultEvent, "window_action", "window_closed", "menu_action" },
        new[] { WorkshopHost.Capability });

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (WorkshopHost.TryReadResult(@event, out var result)) return OnResult(result);
        switch (@event.Name)
        {
            case "mode_start":
                return [
                    new("mode_page", "counter", "社区售货台"),
                    new("mode_text", Value: "正在准备货架…"),
                    WorkshopHost.Request("register_item", "inventory.register", new
                    {
                        Id = "postcard", Name = "社区明信片", StackLimit = 99
                    }),
                    WorkshopHost.Request("register_menu", "menu.register", new { Id = "refresh", Label = "刷新库存" })
                ];
            case "mode_select" when ready:
                return @event.Fields.GetValueOrDefault("choice_id") switch
                {
                    "buy" => [.. View("正在购买…", allowBuy: false), WorkshopHost.Request("buy_item", "shop.purchase", new { OfferId = "postcards" })],
                    "inventory" => [.. View(Summary), WorkshopHost.Request("open_inventory", "inventory.list")],
                    _ => []
                };
            case "window_action" or "menu_action" when inventoryOpen && @event.Fields.GetValueOrDefault("action_id") == "refresh":
                return [WorkshopHost.Request("refresh_inventory", "inventory.list")];
            case "window_closed":
                inventoryOpen = false;
                return [];
            default:
                return [];
        }
    }

    private IReadOnlyList<WorkshopCommand> OnResult(WorkshopHostResult result)
    {
        if (!result.Ok) return View(result.Error == "insufficient_dollars" ? "社区余额不足，无法购买。" : $"操作失败（{result.Error}）");
        switch (result.RequestId)
        {
            case "register_item":
                return [WorkshopHost.Request("register_offer", "shop.register", new { Id = "postcards", ItemId = "postcard", PriceTenths = 50 })];
            case "register_offer":
                ready = true;
                return View(Summary);
            case "buy_item":
                return [.. View("已购买一张社区明信片。"), WorkshopHost.Request("after_purchase", "inventory.list")];
            case "open_inventory" or "refresh_inventory" or "after_purchase":
                quantity = ReadQuantity(result.Data);
                return result.RequestId == "open_inventory" || inventoryOpen
                    ? [WorkshopHost.Request("show_inventory", result.RequestId == "open_inventory" ? "window.open" : "window.update", new
                    {
                        Id = "postcards", Title = "社区库存", Text = $"社区明信片 × {quantity}",
                        Actions = new[] { new { Id = "refresh", Label = "刷新库存" } }
                    })]
                    : [];
            case "show_inventory":
                inventoryOpen = true;
                return [];
            default:
                return [];
        }
    }

    private WorkshopCommand[] View(string text, bool allowBuy = true)
    {
        if (!ready) return [new("mode_text", Value: text)];
        return allowBuy
            ? [new("mode_text", Value: text), new("mode_choice", "buy", "购买一张"), new("mode_choice", "inventory", "打开库存")]
            : [new("mode_text", Value: text), new("mode_choice", "inventory", "打开库存")];
    }

    private static int ReadQuantity(JsonElement data)
    {
        foreach (var item in data.GetProperty("items").EnumerateArray())
        {
            if (item.GetProperty("item_id").GetString()?.EndsWith(":postcard", StringComparison.Ordinal) == true)
                return (int)item.GetProperty("quantity").GetDouble();
        }
        return 0;
    }
}
