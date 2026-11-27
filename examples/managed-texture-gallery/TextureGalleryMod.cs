using System.Globalization;
using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class TextureGalleryMod : IWorkshopMod
{
    private const string Cover = "cover";
    private int marks;

    public WorkshopModDefinition Describe() => new(
        "texture_gallery", "贴图展台", "查看自己的贴图并保存标记数量。", true,
        new[] { "mode_start", "mode_select" }, new[] { "images", "canvas", "storage" })
        { Assets = new[] { new WorkshopAsset(Cover, "TextureGallery.cover.png") } };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == "mode_start")
        {
            @event.Saved.TryGetValue("marks", out var savedCount);
            int.TryParse(savedCount, NumberStyles.None, CultureInfo.InvariantCulture, out marks);
            return Gallery();
        }

        if (@event.Name != "mode_select") return Array.Empty<WorkshopCommand>();
        @event.Fields.TryGetValue("page_id", out var page);
        @event.Fields.TryGetValue("choice_id", out var choice);
        return (page, choice) switch
        {
            ("gallery", "open-preview") => Preview(),
            ("preview", "mark") => Mark(),
            ("preview", "show-records") => Records(),
            ("records", "back-to-gallery") => Gallery(),
            _ => Array.Empty<WorkshopCommand>()
        };
    }

    private WorkshopCommand[] Gallery() => new WorkshopCommand[]
    {
        new("mode_page", "gallery", "贴图展台"),
        new("mode_text", Value: "这张图随 Mod 一起载入。打开预览可以把它放进画布。"),
        new("mode_image", Cover),
        new("score_set", Value: CountText()),
        new("mode_choice", "open-preview", "打开贴图预览")
    };

    private WorkshopCommand[] Preview() => new WorkshopCommand[]
    {
        new("mode_page", "preview", "画布预览"),
        new("mode_text", Value: "标记会记录到这个 Mod 的存档。"),
        new("canvas_clear", Value: "#171D2B"),
        new("canvas_image", "cover-preview", "{\"asset_id\":\"cover\",\"x\":16,\"y\":12,\"w\":172,\"h\":172}"),
        new("canvas_text", "preview-label", "{\"text\":\"贴图位置 (16, 12)\",\"x\":218,\"y\":85,\"color\":\"#FFE6B4\"}"),
        new("mode_choice", "mark", "标记一次"),
        new("mode_choice", "show-records", "查看记录")
    };

    private WorkshopCommand[] Mark()
    {
        if (marks < int.MaxValue) marks++;
        return new WorkshopCommand[]
        {
            new("save_set", "marks", CountText()),
            new("score_set", Value: CountText()),
            new("mode_text", Value: $"已标记 {CountText()} 次。"),
            new("mode_choice", "mark", "再标记一次"),
            new("mode_choice", "show-records", "查看记录")
        };
    }

    private WorkshopCommand[] Records() => new WorkshopCommand[]
    {
        new("mode_page", "records", "标记记录"),
        new("mode_text", Value: $"这个 Mod 已保存 {CountText()} 次标记。"),
        new("mode_choice", "back-to-gallery", "返回展台")
    };

    private string CountText() => marks.ToString(CultureInfo.InvariantCulture);
}
