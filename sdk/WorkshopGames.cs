using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>创建和操作当前 Mod 的本地练习牌桌。筹码只属于练习牌桌。</summary>
/// <remarks>声明 host 能力并订阅 host_result。每个 Mod 最多四张牌桌。所有方法创建排队命令，须从 OnEvent 返回。</remarks>
public static class WorkshopGames
{
    /// <summary>查询可用游戏、二十一点规则选项和牌桌数量上限。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <returns>请求命令。host_result 成功数据包含 games、rules 和 max_tables。</returns>
    public static WorkshopCommand Catalog(string requestId) => WorkshopHost.Request(requestId, "games.catalog");

    /// <summary>创建二十一点练习桌并开始首局。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">当前 Mod 的牌桌 ID，1–48 个小写字母、数字、下划线或连字符，默认 main。</param>
    /// <param name="seed">固定随机种子，0–2147483647，默认 0。</param>
    /// <param name="stake">每局基础下注筹码，1–1000000，默认 100。</param>
    /// <param name="balance">初始练习筹码，0–1000000000，须足以支付首局下注，默认 1000。</param>
    /// <param name="rules">二十一点规则，省略时使用标准规则。</param>
    /// <returns>请求命令。成功数据包含 table_id、game 和 state，后续修改使用 state.sequence。</returns>
    public static WorkshopCommand StartBlackjack(string requestId, string tableId = "main", int seed = 0, int stake = 100, int balance = 1000, WorkshopBlackjackOptions? rules = null) =>
        WorkshopHost.Request(requestId, "games.start", new { table_id = tableId, game = "blackjack", seed, stake, balance, rules = rules ?? new WorkshopBlackjackOptions() });

    /// <summary>创建百家乐练习桌，进入首局下注阶段。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">当前 Mod 的牌桌 ID，1–48 个小写字母、数字、下划线或连字符，默认 main。</param>
    /// <param name="seed">固定随机种子，0–2147483647，默认 0。</param>
    /// <param name="stake">基础下注筹码，1–1000000，默认 100。</param>
    /// <param name="balance">初始练习筹码，0–1000000000，默认 1000。</param>
    /// <returns>请求命令。成功数据包含 table_id、game 和 state。</returns>
    public static WorkshopCommand StartBaccarat(string requestId, string tableId = "main", int seed = 0, int stake = 100, int balance = 1000) =>
        WorkshopHost.Request(requestId, "games.start", new { table_id = tableId, game = "baccarat", seed, stake, balance });

    /// <summary>创建斗地主练习桌并开始首局。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">当前 Mod 的牌桌 ID，1–48 个小写字母、数字、下划线或连字符，默认 main。</param>
    /// <param name="seed">固定随机种子，0–2147483647，默认 0。</param>
    /// <param name="stake">基础下注筹码，1–1000000，默认 100。</param>
    /// <param name="balance">初始练习筹码，0–1000000000，默认 1000。</param>
    /// <returns>请求命令。成功数据包含 table_id、game 和 state。</returns>
    public static WorkshopCommand StartLandlord(string requestId, string tableId = "main", int seed = 0, int stake = 100, int balance = 1000) =>
        WorkshopHost.Request(requestId, "games.start", new { table_id = tableId, game = "landlord", seed, stake, balance });

    /// <summary>读取已有练习牌桌的当前状态和动作序号。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">本 Mod 已创建的牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含 table_id、game、state，历史与合法动作可能按响应预算截短。</returns>
    public static WorkshopCommand Snapshot(string requestId, string tableId = "main") =>
        WorkshopHost.Request(requestId, "games.snapshot", new { table_id = tableId });

    /// <summary>获取引擎对当前练习牌局的操作建议。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">本 Mod 已创建的牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含 table_id 和 hint。</returns>
    public static WorkshopCommand Hint(string requestId, string tableId = "main") =>
        WorkshopHost.Request(requestId, "games.hint", new { table_id = tableId });

    /// <summary>在当前局结束后开始下一局，沿用牌桌和规则。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">本 Mod 已创建的牌桌 ID，默认 main。</param>
    /// <param name="seed">下一局随机种子，0–2147483647，默认 0。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand NextRound(string requestId, int expectedSequence, string tableId = "main", int seed = 0) =>
        WorkshopHost.Request(requestId, "games.next_round", new { table_id = tableId, expected_sequence = expectedSequence, seed });

    /// <summary>重置指定练习牌桌的练习筹码。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">本 Mod 已创建的牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand Reset(string requestId, int expectedSequence, string tableId = "main") =>
        WorkshopHost.Request(requestId, "games.reset", new { table_id = tableId, expected_sequence = expectedSequence });

    /// <summary>关闭指定练习牌桌并释放其名额。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="tableId">本 Mod 已创建的牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含 table_id 和 closed=true。</returns>
    public static WorkshopCommand Close(string requestId, string tableId = "main") =>
        WorkshopHost.Request(requestId, "games.close", new { table_id = tableId });

    /// <summary>让当前二十一点手牌要一张牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">二十一点牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand Hit(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "hit" });

    /// <summary>让当前二十一点手牌停牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">二十一点牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand Stand(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "stand" });

    /// <summary>在规则及筹码允许时让二十一点手牌加倍。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">二十一点牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand Double(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "double" });

    /// <summary>在规则及手牌允许时拆分二十一点手牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">二十一点牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand Split(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "split" });

    /// <summary>在百家乐下注阶段提交一至三项下注。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="bets">一至三项下注，每项使用明确的下注区域和筹码数。</param>
    /// <param name="tableId">百家乐牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand BetBaccarat(string requestId, int expectedSequence, IReadOnlyList<WorkshopBaccaratBet> bets, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "bet", bets = bets.Select(bet => new { kind = BetKind(bet.Kind), amount = bet.Amount }).ToArray() });

    /// <summary>让百家乐牌桌发牌并结算已提交的下注。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">百家乐牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand DealBaccarat(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "deal" });

    /// <summary>在斗地主叫分阶段叫分或以零分不叫。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="score">叫分，范围 0–3。</param>
    /// <param name="tableId">斗地主牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand BidLandlord(string requestId, int expectedSequence, int score, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "bid", score });

    /// <summary>在斗地主轮到自己时选择不出牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="tableId">斗地主牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand PassLandlord(string requestId, int expectedSequence, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "pass" });

    /// <summary>从斗地主手牌中打出指定的一组牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="expectedSequence">最近状态中的 state.sequence，过期时返回 stale_sequence。</param>
    /// <param name="cards">最多二十张牌，须与当前手牌中的点数和花色匹配并组成合法牌型。</param>
    /// <param name="tableId">斗地主牌桌 ID，默认 main。</param>
    /// <returns>请求命令。成功数据包含更新后的 table_id、game 和 state。</returns>
    public static WorkshopCommand PlayLandlordCards(string requestId, int expectedSequence, IReadOnlyList<WorkshopPlayingCard> cards, string tableId = "main") =>
        Action(requestId, expectedSequence, tableId, new { type = "play", cards });

    private static WorkshopCommand Action<T>(string requestId, int expectedSequence, string tableId, T command) =>
        WorkshopHost.Request(requestId, "games.action", new { table_id = tableId, expected_sequence = expectedSequence, command });

    private static string BetKind(WorkshopBaccaratBetKind kind) => kind switch
    {
        WorkshopBaccaratBetKind.Player => "player",
        WorkshopBaccaratBetKind.Banker => "banker",
        WorkshopBaccaratBetKind.Tie => "tie",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}

/// <summary>二十一点练习桌在创建时锁定的规则。</summary>
/// <param name="DealerHitsSoft17">庄家遇软 17 是否继续要牌，默认 false。</param>
/// <param name="AllowDouble">是否允许加倍，默认 true。</param>
/// <param name="AllowSplit">是否允许分牌，默认 true。</param>
/// <param name="DealerStandTotal">庄家停牌点数，范围 12–20，默认 17。</param>
/// <param name="NaturalPayoutNumerator">天然二十一点赔付比的分子，范围 1–10，默认 3。</param>
/// <param name="NaturalPayoutDenominator">天然二十一点赔付比的分母，范围 1–10，默认 2。</param>
/// <param name="DeckCount">牌副数，范围 1–8，默认 1。</param>
public sealed record WorkshopBlackjackOptions(
    [property: JsonPropertyName("dealer_hits_soft_17")] bool DealerHitsSoft17 = false,
    bool AllowDouble = true,
    bool AllowSplit = true,
    int DealerStandTotal = 17,
    int NaturalPayoutNumerator = 3,
    int NaturalPayoutDenominator = 2,
    int DeckCount = 1);

/// <summary>百家乐下注区域。</summary>
public enum WorkshopBaccaratBetKind
{
    /// <summary>闲家。</summary>
    Player,
    /// <summary>庄家。</summary>
    Banker,
    /// <summary>和局。</summary>
    Tie
}

/// <summary>百家乐一项下注。</summary>
/// <param name="Kind">下注区域。</param>
/// <param name="Amount">下注筹码数，1–1000000000，须符合牌桌可用筹码。</param>
public sealed record WorkshopBaccaratBet(WorkshopBaccaratBetKind Kind, int Amount);

/// <summary>斗地主出牌使用的一张牌，点数和花色须与宿主快照一致。</summary>
/// <param name="Rank">点数，普通牌 3–15（14 为 A、15 为 2），小王 16、大王 17。</param>
/// <param name="Suit">普通牌花色编号 0–3，练习牌堆的王使用 4，使用 state 中的原值。</param>
public sealed record WorkshopPlayingCard(int Rank, int Suit);
