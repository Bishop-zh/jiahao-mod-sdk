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
        new[]
        {
            WorkshopEvents.ModeStart,
            WorkshopEvents.ModeSelect,
            WorkshopHost.ResultEvent,
            WorkshopEvents.WindowAction,
            WorkshopEvents.WindowClosed,
            WorkshopEvents.MenuAction
        },
        new[] { WorkshopHost.Capability })
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (WorkshopHost.TryReadResult(@event, out var result)) return OnResult(result);
        switch (@event.Name)
        {
            case WorkshopEvents.ModeStart:
                return [
                    WorkshopMode.ShowPage("counter", "社区售货台"),
                    WorkshopMode.SetText("正在准备货架…"),
                    WorkshopInventory.Register("register_item", "postcard", "社区明信片", stackLimit: 99),
                    WorkshopMenu.RegisterAction("register_menu", "refresh", "刷新库存")
                ];
            case WorkshopEvents.ModeSelect when ready:
                return @event.Fields.GetValueOrDefault("choice_id") switch
                {
                    "buy" => [.. View("正在购买…", allowBuy: false), WorkshopShop.Purchase("buy_item", "postcards")],
                    "inventory" => [.. View(Summary), WorkshopInventory.List("open_inventory")],
                    _ => []
                };
            case WorkshopEvents.WindowAction or WorkshopEvents.MenuAction when inventoryOpen && @event.Fields.GetValueOrDefault("action_id") == "refresh":
                return [WorkshopInventory.List("refresh_inventory")];
            case WorkshopEvents.WindowClosed:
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
                return [WorkshopShop.Register("register_offer", "postcards", "postcard", priceTenths: 50)];
            case "register_offer":
                ready = true;
                return View(Summary);
            case "buy_item":
                return [.. View("已购买一张社区明信片。"), WorkshopInventory.List("after_purchase")];
            case "open_inventory" or "refresh_inventory" or "after_purchase":
                quantity = ReadQuantity(result.Data);
                return result.RequestId == "open_inventory" || inventoryOpen
                    ? [result.RequestId == "open_inventory"
                        ? WorkshopWindows.Open("show_inventory", "postcards", title: "社区库存",
                            text: $"社区明信片 × {quantity}",
                            actions: new[] { new WorkshopWindowAction("refresh", "刷新库存") })
                        : WorkshopWindows.Update("show_inventory", "postcards", title: "社区库存",
                            text: $"社区明信片 × {quantity}",
                            actions: new[] { new WorkshopWindowAction("refresh", "刷新库存") })]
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
        if (!ready) return [WorkshopMode.SetText(text)];
        return allowBuy
            ? [WorkshopMode.SetText(text), WorkshopMode.AddChoice("buy", "购买一张"), WorkshopMode.AddChoice("inventory", "打开库存")]
            : [WorkshopMode.SetText(text), WorkshopMode.AddChoice("inventory", "打开库存")];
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
