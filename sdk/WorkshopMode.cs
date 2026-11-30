using System.Globalization;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>创建玩法页面的显示命令。把命令从游戏模式的 OnEvent 返回，由宿主在当前批次应用。</summary>
public static class WorkshopMode
{
    /// <summary>打开一页并清空上一页的正文、控件、画布和对话。必须放在返回批次的第一项。</summary>
    /// <param name="pageId">页面稳定 ID，遵循 Mod 内容键格式，最多 64 字符。</param>
    /// <param name="title">非空单行标题，最多 96 个字符。</param>
    /// <returns>mode_page 命令，应用后后续事件携带当前 page_id。</returns>
    public static WorkshopCommand ShowPage(string pageId, string title) => new("mode_page", pageId, title);

    /// <summary>设置当前玩法窗口标题。</summary>
    /// <param name="title">标题文字，UTF-8 编码最多 1024 字节。</param>
    /// <returns>mode_title 显示命令。</returns>
    public static WorkshopCommand SetTitle(string title) => new("mode_title", Value: title);

    /// <summary>替换当前玩法正文。</summary>
    /// <param name="text">正文文字，UTF-8 编码最多 1024 字节。</param>
    /// <returns>mode_text 显示命令。</returns>
    public static WorkshopCommand SetText(string text) => new("mode_text", Value: text);

    /// <summary>添加一个选项按钮。同批选项会替换当前选项列表，最多八个。</summary>
    /// <param name="choiceId">按钮稳定 ID。同批选项 ID 须唯一。</param>
    /// <param name="label">按钮文字，UTF-8 编码最多 1024 字节。</param>
    /// <returns>mode_choice 命令。点击后触发 mode_select，字段 choice_id 为指定 ID。</returns>
    public static WorkshopCommand AddChoice(string choiceId, string label) => new("mode_choice", choiceId, label);

    /// <summary>添加一个文本输入框。须声明 input 能力，同批最多六个。</summary>
    /// <param name="inputId">输入框稳定 ID。同批输入框 ID 须唯一。</param>
    /// <param name="label">输入框标签，UTF-8 编码最多 1024 字节。</param>
    /// <returns>mode_input 命令。提交后触发 mode_submit，包含 input_id 和 text。</returns>
    public static WorkshopCommand AddInput(string inputId, string label) => new("mode_input", inputId, label);

    /// <summary>结束当前玩法并显示终局文字。宿主同时撤销异步工作、计时器和归属该玩法的 UI。</summary>
    /// <param name="text">终局文字，UTF-8 编码最多 1024 字节。</param>
    /// <returns>mode_end 命令。</returns>
    public static WorkshopCommand End(string text) => new("mode_end", Value: text);

    /// <summary>显示数值进度。</summary>
    /// <param name="value">当前值，须为有限数，范围为 0 到 maximum。</param>
    /// <param name="maximum">最大值，须为大于零的有限数。</param>
    /// <returns>mode_progress 显示命令。</returns>
    public static WorkshopCommand SetProgress(double value, double maximum) =>
        new("mode_progress", Value: JsonSerializer.Serialize(new { value, max = maximum }));

    /// <summary>显示作者在 Assets 中声明的内嵌图片。须声明 images 能力。</summary>
    /// <param name="assetId">当前 Mod 已声明的图片资源 ID。</param>
    /// <returns>mode_image 命令。同批最多显示一张主图片。</returns>
    public static WorkshopCommand SetImage(string assetId) => new("mode_image", assetId);

    /// <summary>设置当前玩法显示的整数分数。</summary>
    /// <param name="score">分数，范围 -2147483647 到 2147483647。</param>
    /// <returns>score_set 显示命令。</returns>
    public static WorkshopCommand SetScore(int score) => new("score_set", Value: score.ToString(CultureInfo.InvariantCulture));

    /// <summary>设置玩法文字颜色与强调色。须声明 theme 能力。省略的颜色保留宿主默认表现。</summary>
    /// <param name="textColor">文字颜色，格式 #RRGGBB 或 #RRGGBBAA，省略时不指定。</param>
    /// <param name="accentColor">强调色，格式 #RRGGBB 或 #RRGGBBAA，省略时不指定。</param>
    /// <returns>mode_theme 命令。</returns>
    public static WorkshopCommand SetTheme(string? textColor = null, string? accentColor = null) =>
        new("mode_theme", Value: JsonSerializer.Serialize(new Theme(textColor, accentColor)));

    /// <summary>请求桌宠显示气泡文字。须声明 bubble 能力。</summary>
    /// <param name="text">气泡文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>bubble_say 命令。</returns>
    public static WorkshopCommand Say(string text) => new("bubble_say", Value: text);

    private sealed record Theme(
        [property: System.Text.Json.Serialization.JsonPropertyName("text_color")]
        [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string? TextColor,
        [property: System.Text.Json.Serialization.JsonPropertyName("accent_color")]
        [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string? AccentColor);
}

/// <summary>绘制 640 × 240 的玩法画布。须声明 canvas 能力，绘制同一 ID 会替换原图元。</summary>
/// <remarks>文档中的 640 × 240 是通用玩法页尺寸。传给 WorkshopCanvasWindows.Draw 时，使用窗口布局回执中的内容区尺寸。</remarks>
public static class WorkshopCanvas
{
    /// <summary>清空所有画布图元并设置背景色。</summary>
    /// <param name="color">背景色，格式 #RRGGBB 或 #RRGGBBAA。</param>
    /// <returns>canvas_clear 命令。</returns>
    public static WorkshopCommand Clear(string color) => new("canvas_clear", Value: color);

    /// <summary>绘制或更新矩形。</summary>
    /// <param name="id">图元稳定 ID，最多 64 字符。</param>
    /// <param name="x">左上角横坐标，范围 0–640。</param>
    /// <param name="y">左上角纵坐标，范围 0–240。</param>
    /// <param name="width">非负宽度，矩形右边界须不超过 640。</param>
    /// <param name="height">非负高度，矩形下边界须不超过 240。</param>
    /// <param name="color">填充颜色，格式 #RRGGBB 或 #RRGGBBAA。</param>
    /// <returns>canvas_rect 命令。所有坐标须为有限数。</returns>
    public static WorkshopCommand DrawRectangle(string id, double x, double y, double width, double height, string color) =>
        new("canvas_rect", id, JsonSerializer.Serialize(new { x, y, w = width, h = height, color }));

    /// <summary>绘制或更新画布文字。</summary>
    /// <param name="id">图元稳定 ID，最多 64 字符。</param>
    /// <param name="text">显示文字。连同图元参数序列化后的 UTF-8 命令最多 1024 字节。</param>
    /// <param name="x">文字横坐标，范围 0–640，须为有限数。</param>
    /// <param name="y">文字纵坐标，范围 0–240，须为有限数。</param>
    /// <param name="color">文字颜色，格式 #RRGGBB 或 #RRGGBBAA。</param>
    /// <returns>canvas_text 命令。</returns>
    public static WorkshopCommand DrawText(string id, string text, double x, double y, string color) =>
        new("canvas_text", id, JsonSerializer.Serialize(new { text, x, y, color }));

    /// <summary>在画布绘制或更新内嵌图片。须同时声明 images 能力，最多八张。</summary>
    /// <param name="id">图元稳定 ID，最多 64 字符。</param>
    /// <param name="assetId">当前 Mod 已声明的图片资源 ID。</param>
    /// <param name="x">左上角横坐标，范围 0–640。</param>
    /// <param name="y">左上角纵坐标，范围 0–240。</param>
    /// <param name="width">正数宽度，图片右边界须不超过 640。</param>
    /// <param name="height">正数高度，图片下边界须不超过 240。</param>
    /// <returns>canvas_image 命令。所有坐标须为有限数。</returns>
    public static WorkshopCommand DrawImage(string id, string assetId, double x, double y, double width, double height) =>
        new("canvas_image", id, JsonSerializer.Serialize(new { asset_id = assetId, x, y, w = width, h = height }));
}
