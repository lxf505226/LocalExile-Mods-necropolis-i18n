using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using GameServer.Core.Protocol.Instance;
using GameServer.Core.Protocol.Login;
using GameServer.Core.World;
using GameServer.Core.Diagnostics;

static partial class GmCommandsRules
{
    internal const string ChargesUsage = "/charges [endurance|frenzy|power <count>] | /charges add <type> [count] | /charges clear " +
        "(dev: 显示当前充能、上限、下限与剩余时间；可设置、获得或清除充能)";

    // /charges: shows the charges, or sets (no refresh roll), gains (as a skill would: refreshes, can reach the maximum
    // chance) or clears them. The ticker applies the change within a step.
    internal static async Task ChargesCommand(Player player, string[] args)
    {
        if (args.Length == 1 && Charges.Parse(args[0]) is not null) throw new ArgumentException("需要充能数量");
        var session = ChargesOf(player);
        if (args.Length == 0)
        {
            double now = player.Clock.Elapsed.TotalSeconds;
            string text = string.Join("; ", Charges.Types.Select(t =>
            {
                var l = session.Limits(t);
                return $"{Charges.Name(t)}{(session.Converted(t) ? $"（视为 {Charges.SpecialName(t)}）" : "")} {session.Effective(t)}/{l.Maximum} （下限 {l.Minimum}，" +
                    $"{l.DurationMs / 1000.0:0.###} 秒，剩余 {session.State.Remaining(t, now):0.0} 秒）";
            }));
            await player.Commands!.Reply($"充能：{text}。");
            return;
        }
        if (args[0].Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            session.Enqueue(new ChargeEvent.Set(null, 0));
            await player.Commands!.Reply("充能已清除。");
            return;
        }
        bool add = args[0].Equals("add", StringComparison.OrdinalIgnoreCase);
        if (add) args = args[1..];
        if (args.Length == 0 || Charges.Parse(args[0]) is not { } type) throw new ArgumentException("可用值：endurance、frenzy 或 power");
        int count = args.Length > 1 ? int.Parse(args[1]) : 1;
        if (count < 0) throw new ArgumentException("数量需为 0 或以上");
        session.Enqueue(add ? new ChargeEvent.Grant(type, count, "/charges add") : new ChargeEvent.Set(type, count));
        await player.Commands!.Reply($"{(add ? "正在获得" : "正在设置")} {count} 层 {Charges.Name(type)} 充能。");
    }
}
