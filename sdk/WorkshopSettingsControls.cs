using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>设置页面节点类型。每种类型的专属属性由宿主验证。</summary>
[JsonConverter(typeof(WorkshopSettingsEnumConverter))]
public enum WorkshopSettingsControlType
{
    /// <summary>纵向容器，接受 Children 和 Align。</summary>
    Column,
    /// <summary>横向容器，接受 Children 和 Align。</summary>
    Row,
    /// <summary>滚动容器，Children 必须恰有一个子节点。</summary>
    Scroll,
    /// <summary>单行标签，接受 Text 和 Align。</summary>
    Label,
    /// <summary>正文文本，接受 Text 和 Align。</summary>
    Text,
    /// <summary>文本输入框，接受 Placeholder。</summary>
    Input,
    /// <summary>动作按钮，接受 Text 和 Submit。</summary>
    Button,
    /// <summary>内嵌图片，接受 AssetId 和 Fit，宽高须大于零。</summary>
    Image,
    /// <summary>绘制画布，接受 Background 和 Primitives，宽高须大于零。</summary>
    Canvas
}

/// <summary>控件内容的对齐方式。</summary>
[JsonConverter(typeof(WorkshopSettingsEnumConverter))]
public enum WorkshopSettingsAlignment
{
    /// <summary>起始边对齐。</summary>
    Start,
    /// <summary>居中。</summary>
    Center,
    /// <summary>末端边对齐。</summary>
    End
}

/// <summary>使用宿主主题中的文本或按钮层级。</summary>
[JsonConverter(typeof(WorkshopSettingsEnumConverter))]
public enum WorkshopSettingsTone
{
    /// <summary>普通内容。</summary>
    Plain,
    /// <summary>弱化内容。</summary>
    Muted,
    /// <summary>强调内容。</summary>
    Accent,
    /// <summary>主要操作。</summary>
    Primary,
    /// <summary>标题。</summary>
    Title
}

/// <summary>图片在控件区域中的缩放方式。</summary>
[JsonConverter(typeof(WorkshopSettingsEnumConverter))]
public enum WorkshopSettingsImageFit
{
    /// <summary>保持比例并完整显示。</summary>
    Contain,
    /// <summary>保持比例并覆盖区域。</summary>
    Cover,
    /// <summary>拉伸到控件宽高。</summary>
    Stretch
}

/// <summary>设置画布支持的绘制图元。</summary>
[JsonConverter(typeof(WorkshopSettingsEnumConverter))]
public enum WorkshopSettingsPrimitiveKind
{
    /// <summary>矩形，填写 W、H 和 Color。</summary>
    Rect,
    /// <summary>圆形，填写 Radius 和 Color。</summary>
    Circle,
    /// <summary>文本，填写 Text 和 Color。</summary>
    Text,
    /// <summary>图片，填写 W、H 和 AssetId。</summary>
    Image
}

/// <summary>设置页的一个控件。整页最多 100 个节点、八层；可选属性为 null 时省略，由宿主采用默认值。</summary>
/// <param name="Id">页内唯一的节点 ID，须满足 SDK ID 规则。</param>
/// <param name="Type">控件类型；只填写该类型支持的专属属性。</param>
public sealed record WorkshopSettingsControl(string Id, WorkshopSettingsControlType Type)
{
    /// <summary>容器的子节点，仅 Column、Row、Scroll 支持；Scroll 必须包含一个子节点。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkshopSettingsControl>? Children { get; init; }

    /// <summary>设计逻辑宽度，范围 0–2048；Image 和 Canvas 必须大于零。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>设计逻辑高度，范围 0–2048；Image 和 Canvas 必须大于零。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>是否占用剩余布局空间，省略时为 false。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Grow { get; init; }

    /// <summary>Column、Row、Label、Text 的对齐方式，省略时为 Start。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsAlignment? Align { get; init; }

    /// <summary>宿主主题层级，省略时为 Plain。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsTone? Tone { get; init; }

    /// <summary>是否显示，省略时为 true。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>是否启用，省略时为 true；禁用的父节点同时禁用其后代。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enabled { get; init; }

    /// <summary>是否发送此节点的 settings_ui_input 输入事件，省略时为 false。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyInput { get; init; }

    /// <summary>Label、Text 或 Button 的文字，最多 8192 个 UTF-8 字节。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Input 的输入提示，最多 256 个 UTF-8 字节。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Placeholder { get; init; }

    /// <summary>Button 提交时关联的 Input 节点 ID；省略或空字符串表示普通动作。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Submit { get; init; }

    /// <summary>Scroll 是否自动跟随末尾，省略时为 false。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Follow { get; init; }

    /// <summary>Image 引用的图片 ID，须先通过 WorkshopAsset 声明为 DLL 内嵌资源。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AssetId { get; init; }

    /// <summary>Image 的图片缩放方式，省略时为 Contain。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsImageFit? Fit { get; init; }

    /// <summary>Canvas 的背景颜色，格式为 #RRGGBB 或 #RRGGBBAA，省略时为 #202632。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Background { get; init; }

    /// <summary>Canvas 图元，最多 512 项；图元必须位于画布边界内。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkshopSettingsPrimitive>? Primitives { get; init; }

}

/// <summary>局部更新已有控件的显示内容。填写适合目标类型的属性，null 属性保留原值；至少填写一项。</summary>
public sealed record WorkshopSettingsControlChanges
{
    /// <summary>Column、Row、Label、Text 的对齐方式，省略时为 Start。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsAlignment? Align { get; init; }

    /// <summary>宿主主题层级，省略时为 Plain。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsTone? Tone { get; init; }

    /// <summary>是否显示，省略时为 true。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>是否启用，省略时为 true；禁用的父节点同时禁用其后代。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enabled { get; init; }

    /// <summary>Label、Text 或 Button 的文字，最多 8192 个 UTF-8 字节。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Input 的输入提示，最多 256 个 UTF-8 字节。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Placeholder { get; init; }

    /// <summary>Image 引用的图片 ID，须先通过 WorkshopAsset 声明为 DLL 内嵌资源。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AssetId { get; init; }

    /// <summary>Image 的图片缩放方式，省略时为 Contain。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkshopSettingsImageFit? Fit { get; init; }

    /// <summary>Canvas 的背景颜色，格式为 #RRGGBB 或 #RRGGBBAA，省略时为 #202632。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Background { get; init; }

    /// <summary>Canvas 图元，最多 512 项；图元必须位于画布边界内。 null 时保留原值。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkshopSettingsPrimitive>? Primitives { get; init; }

}

/// <summary>画布中的一个图元。每个图元填写对应 Kind 的全部专属属性，其余专属属性留空。</summary>
/// <param name="Id">同一画布内唯一的图元 ID。</param>
/// <param name="Kind">图元类型，决定所需的专属属性。</param>
/// <param name="X">横向坐标，采用画布设计逻辑单位；圆形为圆心，其余为起点。</param>
/// <param name="Y">纵向坐标，采用画布设计逻辑单位；圆形为圆心，其余为起点。</param>
public sealed record WorkshopSettingsPrimitive(string Id, WorkshopSettingsPrimitiveKind Kind, double X, double Y)
{
    /// <summary>Rect 或 Image 的宽度，须大于零，图元右边缘不能超过画布。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? W { get; init; }

    /// <summary>Rect 或 Image 的高度，须大于零，图元下边缘不能超过画布。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? H { get; init; }

    /// <summary>Circle 的半径，须大于零且整个圆位于画布内。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Radius { get; init; }

    /// <summary>Text 的文字，最多 1024 个 UTF-8 字节。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Rect、Circle、Text 的颜色，格式为 #RRGGBB 或 #RRGGBBAA。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Image 的内嵌图片 ID，来自 WorkshopAsset；图片图元省略 Color。</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AssetId { get; init; }

}

internal sealed class WorkshopSettingsEnumConverter : JsonStringEnumConverter
{
    public WorkshopSettingsEnumConverter() : base(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false) { }
}
