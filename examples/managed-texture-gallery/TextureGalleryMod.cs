using System.Globalization;
using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class TextureGalleryMod : IWorkshopMod
{
    private const string Cover = "cover";
    private int marks;

    public WorkshopModDefinition Describe() => new(
        "texture_gallery", "贴图展台", "查看自己的贴图并保存标记数量。", true,
        new[] { WorkshopEvents.ModeStart, WorkshopEvents.ModeSelect }, new[] { WorkshopCapabilities.Images, WorkshopCapabilities.Canvas, WorkshopCapabilities.Storage })
    {
        ApiVersion = WorkshopHost.TypedApiVersion,
        Assets = new[] { new WorkshopAsset(Cover, "TextureGallery.cover.png") }
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopEvents.ModeStart)
        {
            @event.Saved.TryGetValue("marks", out var savedCount);
            int.TryParse(savedCount, NumberStyles.None, CultureInfo.InvariantCulture, out marks);
            return Gallery();
        }

        if (@event.Name != WorkshopEvents.ModeSelect) return Array.Empty<WorkshopCommand>();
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
        WorkshopMode.ShowPage("gallery", "贴图展台"),
        WorkshopMode.SetText("这张图随 Mod 一起载入。打开预览可以把它放进画布。"),
        WorkshopMode.SetImage(Cover),
        WorkshopMode.SetScore(marks),
        WorkshopMode.AddChoice("open-preview", "打开贴图预览")
    };

    private WorkshopCommand[] Preview() => new WorkshopCommand[]
    {
        WorkshopMode.ShowPage("preview", "画布预览"),
        WorkshopMode.SetText("标记会记录到这个 Mod 的存档。"),
        WorkshopCanvas.Clear("#171D2B"),
        WorkshopCanvas.DrawImage("cover-preview", Cover, x: 16, y: 12, width: 172, height: 172),
        WorkshopCanvas.DrawText("preview-label", "贴图位置 (16, 12)", x: 218, y: 85, color: "#FFE6B4"),
        WorkshopMode.AddChoice("mark", "标记一次"),
        WorkshopMode.AddChoice("show-records", "查看记录")
    };

    private WorkshopCommand[] Mark()
    {
        if (marks < int.MaxValue) marks++;
        return new WorkshopCommand[]
        {
            WorkshopStorage.Set("marks", CountText()),
            WorkshopMode.SetScore(marks),
            WorkshopMode.SetText($"已标记 {CountText()} 次。"),
            WorkshopMode.AddChoice("mark", "再标记一次"),
            WorkshopMode.AddChoice("show-records", "查看记录")
        };
    }

    private WorkshopCommand[] Records() => new WorkshopCommand[]
    {
        WorkshopMode.ShowPage("records", "标记记录"),
        WorkshopMode.SetText($"这个 Mod 已保存 {CountText()} 次标记。"),
        WorkshopMode.AddChoice("back-to-gallery", "返回展台")
    };

    private string CountText() => marks.ToString(CultureInfo.InvariantCulture);
}
