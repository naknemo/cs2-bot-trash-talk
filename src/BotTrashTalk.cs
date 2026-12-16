// BotTrashTalk for CS2 (CounterStrikeSharp): bots talk to the player they just fought. Only that player sees it.
//  - a line that fits how it ended: headshot, knife, a lucky last bit of health, not a scratch, a streak
//  - an answer when the player talks back ("ez", "lucky", "nice bot", "gg")
//  - every line is in lines.json in the plugin's data folder: change them, add your own, then css_bottalk_reload
// !bottalk turns it off for yourself, and that is remembered.
using System.Text.Encodings.Web;
using System.Text.Json;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Logging;

namespace BotTrashTalk;

public class BotTrashTalkConfig : BasePluginConfig
{
    public int ChancePercent { get; set; } = 40;               // how often a fight with a bot gets a line
    public int SecondsBetweenLines { get; set; } = 6;          // per player
    public bool AnswerPlayers { get; set; } = true;
    public int AnswerForSeconds { get; set; } = 90;            // how long after a fight the bot still answers
    public bool GreetOnFirstFight { get; set; } = true;
}

public class Answer
{
    public List<string> Words { get; set; } = new();
    public List<string> Lines { get; set; } = new();
}

public class TalkLines                                         // {0} = health left, or the length of the streak
{
    public List<string> Greeting { get; set; } = new()
    {
        "hey, wanna warm up?", "oh, a challenger. let's go", "finally someone to play with", "gl hf", "who wants to lose first?",
        "gl hf. mostly hf for me", "warmup's over, you're up", "don't worry, I'll go easy. no I won't",
        "I've been practising on this map for 10 years", "hi! nice crosshair, shame about the aim", "loading aimbot.exe... just kidding. or am I",
        "ready when you are. I'm always ready", "let's see what you've got", "they told me there'd be a challenge here",
        "no pressure, but I never miss. mostly", "I hope you warmed up",
    };
    public List<string> BotWon { get; set; } = new()
    {
        "gg, close one", "nice try! one more?", "you'll get me next round", "gg", "good fight", "almost had me", "unlucky! go again",
        "you're getting closer", "that was fun, again?", "not bad, not bad", "one more, you got this", "gg, you'll beat me soon", "ez", "gg ez",
        "diff", "nice try", "warmed up yet?", "one more?", "next", "free", "keep trying, you'll get one eventually", "I could do this all day",
        "that's one more for the bot", "maybe try the other mouse button", "close... not really", "go again? I need the practice. no I don't",
        "you were so close. to the wall", "was your ping 999 or something?", "your crosshair was on vacation", "nice try, I guess",
        "are you playing with a controller?", "too easy", "is your monitor on?", "back to warmup?", "sit", "1", "skill issue",
        "try aiming at my head, it helps", "was that your main?", "my grandma clicks faster", "did you forget your mouse?",
        "that's going in my highlight reel", "you peeked like a bot. and I'm the bot", "I barely moved", "I wasn't even looking",
        "you can uninstall now",
    };
    public List<string> BotLost { get; set; } = new()
    {
        "gg wp!", "ok you got me", "nice shot", "good one", "well played", "you're good at this", "clean", "nice, again!", "teach me that",
        "ok ok, nice", "that was a good peek", "lucky.", "lag.", "my ping was 999", "one more", "that was a fluke", "ok that was good",
        "I let you have that one", "you won't get the next one", "nice shot. don't get used to it", "I slipped", "my mouse died", "rematch. now.",
        "I was lagging, I swear", "I was just testing you", "my cat walked over the keyboard", "the sun was in my eyes",
        "even a broken clock is right twice a day", "you got lucky and you know it", "...", "ok that was clean", "respect", "wait, what",
        "I'm not mad, just disappointed", "good aim. I'm adjusting", "hacks? hacks.", "who taught you that?", "fine. FINE.", "ok you're not bad",
        "that's it, I'm trying now", "respect. but it won't happen again", "enjoy it while it lasts", "I'm reporting you for being too good",
        "screenshotted. for evidence",
    };
    public List<string> BotWonHeadshot { get; set; } = new()
    {
        "boom. headshot", "one tap", "right in the head", "tap tap", "click. head. next", "that was a free hs", "my crosshair lives at head height",
        "dink", "that's how you aim", "dome'd",
    };
    public List<string> BotLostHeadshot { get; set; } = new()
    {
        "ok that headshot was rude", "my helmet did nothing", "right in the head?! ok", "nice tap, lucky though", "dink. I felt that",
        "who aims at heads, honestly",
    };
    public List<string> BotWonKnife { get; set; } = new()
    {
        "knifed. go watch the replay", "that's humiliating", "stabbed. you'll be in my montage", "knife > your gun apparently",
    };
    public List<string> BotLostKnife { get; set; } = new()
    {
        "you KNIFED me?", "ok that's just embarrassing", "I'm deleting myself", "knifed by a human. uninstalling",
    };
    public List<string> BotWonLowHealth { get; set; } = new()
    {
        "close one... for you", "{0} hp is all I need", "on {0} hp. still won", "that was a little too close", "I had you the whole time. mostly",
    };
    public List<string> BotLostLowHealth { get; set; } = new()
    {
        "you had {0} hp. {0}!", "so close. next time", "one more bullet and you were done", "ugh, {0} hp", "I was one shot away",
    };
    public List<string> BotWonFullHealth { get; set; } = new()
    {
        "not a scratch", "full hp. didn't even need armour", "flawless", "you didn't even touch me", "100 hp. you dealt 0",
    };
    public List<string> BotLostFullHealth { get; set; } = new()
    {
        "you didn't even take damage? ok", "flawless. fine. FINE", "I didn't hit you once? my aim is broken", "wow, not a scratch on you",
    };
    public List<string> BotWonStreak { get; set; } = new()
    {
        "{0} in a row. want me to stop?", "that's {0}. keep coming", "{0}-0. should I go easy?", "{0} straight. this is getting sad",
        "streak: {0}. you okay?",
    };
    public List<string> BotLostStreak { get; set; } = new()
    {
        "{0} in a row?! okay, okay", "{0} straight. are you cheating?", "{0}. I need a break", "fine, you're good. {0} in a row",
        "{0} wins in a row... I'm calling my coach",
    };
    public List<Answer> Answers { get; set; } = new()
    {
        new() { Words = new() { "hack", "hacks", "hacker", "cheat", "cheats", "cheater", "aimbot", "wh", "walls" },
            Lines = new() { "it's called practice", "I'm not hacking, you're just slow", "report me. I'll wait", "no hacks, just skill" } },
        new() { Words = new() { "ez", "easy", "ezz", "ezpz" },
            Lines = new() { "ez? we'll see", "easy for who?", "say that after the next one", "big talk", "ez? check the scoreboard" } },
        new() { Words = new() { "noob", "nub", "bad", "trash", "garbage", "dogshit", "shit", "useless" },
            Lines = new() { "says you", "I'm literally a bot", "trash? I'm the one winning", "keep typing, I'll keep shooting", "stay mad" } },
        new() { Words = new() { "lucky", "luck", "fluke" },
            Lines = new() { "luck is skill", "lucky? every round?", "keep telling yourself that" } },
        new() { Words = new() { "bot", "bots", "robot" },
            Lines = new() { "yes, I'm a bot. and?", "beep boop. you're dead", "a bot is beating you. think about that" } },
        new() { Words = new() { "gg", "ggs", "ggwp" },
            Lines = new() { "gg", "gg, go next", "gg wp. mostly gg for me", "ggs" } },
        new() { Words = new() { "wp", "nice", "ns", "nt" },
            Lines = new() { "thanks, I know", "ty ty", "nice? that was average" } },
        new() { Words = new() { "lol", "lmao", "haha", "xd", "lmfao" },
            Lines = new() { "laugh now", "lol", "glad you're having fun", "you won't be laughing next round" } },
        new() { Words = new() { "hi", "hello", "hey", "yo", "sup" },
            Lines = new() { "hey", "hi. ready to lose?", "yo" } },
    };
}

public class BotTrashTalk : BasePlugin, IPluginConfig<BotTrashTalkConfig>
{
    public override string ModuleName => "BotTrashTalk";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "";
    public override string ModuleDescription => "Bots talk to the player they fight";

    public BotTrashTalkConfig Config { get; set; } = new();
    public void OnConfigParsed(BotTrashTalkConfig config) => Config = config;

    private sealed class Memory
    {
        public int BotWins, PlayerWins;                        // in a row
        public string Bot = "";
        public DateTime Fight = DateTime.MinValue, Said = DateTime.MinValue, Answered = DateTime.MinValue;
        public bool Greeted;
    }

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private string _dir = "";
    private TalkLines _lines = new();
    private readonly Dictionary<ulong, Memory> _mem = new();
    private HashSet<ulong> _off = new();

    public override void Load(bool hotReload)
    {
        _dir = Path.GetFullPath(Path.Combine(ModuleDirectory, "..", "..", "data", "BotTrashTalk"));
        Directory.CreateDirectory(_dir);
        ReadLines();
        try { if (File.Exists(OffFile)) _off = JsonSerializer.Deserialize<HashSet<ulong>>(File.ReadAllText(OffFile)) ?? new(); }
        catch (Exception e) { Logger.LogWarning("off.json could not be read: {Error}", e.Message); }
        RegisterListener<Listeners.OnMapStart>(_ => _mem.Clear());
        AddCommandListener("say", OnSay, HookMode.Post);
        AddCommandListener("say_team", OnSay, HookMode.Post);
    }

    private string OffFile => Path.Combine(_dir, "off.json");

    private string ReadLines()
    {
        var f = Path.Combine(_dir, "lines.json");
        try
        {
            if (!File.Exists(f)) File.WriteAllText(f, JsonSerializer.Serialize(_lines, Json));
            else _lines = JsonSerializer.Deserialize<TalkLines>(File.ReadAllText(f)) ?? new();
            return "Lines loaded.";
        }
        catch (Exception e)
        {
            Logger.LogError("lines.json has a mistake, the old lines are still used: {Error}", e.Message);
            return "lines.json has a mistake, the old lines are still used: " + e.Message;
        }
    }

    private static bool Human(CCSPlayerController? p) => p is { IsValid: true, IsBot: false, IsHLTV: false } && p.SteamID > 76561197960265728UL;
    private static bool Bot(CCSPlayerController? p) => p is { IsValid: true, IsBot: true, IsHLTV: false };
    private Memory Of(ulong id) => _mem.TryGetValue(id, out var m) ? m : _mem[id] = new Memory();
    private static string? Pick(List<string>? l, int n = 0) => l == null || l.Count == 0 ? null : l[Random.Shared.Next(l.Count)].Replace("{0}", n.ToString());

    [GameEventHandler]
    public HookResult OnDeath(EventPlayerDeath e, GameEventInfo info)
    {
        var v = e.Userid; var a = e.Attacker;
        bool botWon = Bot(a) && Human(v);
        if (!botWon && !(Bot(v) && Human(a))) return HookResult.Continue;
        var human = botWon ? v! : a!; var bot = botWon ? a! : v!;
        if (human.TeamNum == bot.TeamNum) return HookResult.Continue;
        var m = Of(human.SteamID);
        m.Fight = DateTime.UtcNow; m.Bot = bot.PlayerName;
        if (botWon) { m.BotWins++; m.PlayerWins = 0; } else { m.PlayerWins++; m.BotWins = 0; }
        if (_off.Contains(human.SteamID) || (DateTime.UtcNow - m.Said).TotalSeconds < Config.SecondsBetweenLines) return HookResult.Continue;
        int hp = a!.PlayerPawn.Value?.Health ?? 0, streak = botWon ? m.BotWins : m.PlayerWins;
        bool knife = e.Weapon.Contains("knife") || e.Weapon.Contains("bayonet");
        bool first = Config.GreetOnFirstFight && !m.Greeted;
        if (!first && Random.Shared.Next(100) >= Config.ChancePercent) return HookResult.Continue;
        string? text = first ? Pick(_lines.Greeting) : Line(botWon, streak, e.Headshot, knife, hp);
        m.Greeted = true;
        if (text != null) Say(human.SteamID, m, text, 0.6f);
        return HookResult.Continue;
    }

    private string? Line(bool botWon, int streak, bool headshot, bool knife, int hp)
    {
        var l = _lines;
        if (streak >= 3 && streak % 2 == 1 && Pick(botWon ? l.BotWonStreak : l.BotLostStreak, streak) is { } s) return s;
        if (Random.Shared.NextDouble() >= 0.3)                 // not always about how it ended, or it gets old
        {
            string? t = knife ? Pick(botWon ? l.BotWonKnife : l.BotLostKnife)
                : hp is > 0 and <= 20 ? Pick(botWon ? l.BotWonLowHealth : l.BotLostLowHealth, hp)
                : headshot ? Pick(botWon ? l.BotWonHeadshot : l.BotLostHeadshot)
                : hp >= 100 ? Pick(botWon ? l.BotWonFullHealth : l.BotLostFullHealth) : null;
            if (t != null) return t;
        }
        return Pick(botWon ? l.BotWon : l.BotLost);
    }

    private void Say(ulong id, Memory m, string text, float delay)
    {
        bool hint = m.Said == DateTime.MinValue;
        string bot = m.Bot;
        m.Said = DateTime.UtcNow;
        AddTimer(delay, () =>
        {
            if (Utilities.GetPlayerFromSteamId(id) is not { } p || !Human(p) || _off.Contains(id)) return;
            p.PrintToChat($" {ChatColors.LightRed}{bot}{ChatColors.Default}: {text}{(hint ? $" {ChatColors.Grey}(!bottalk turns this off)" : "")}");
        });
    }

    private HookResult OnSay(CCSPlayerController? p, CommandInfo info)
    {
        if (!Config.AnswerPlayers || !Human(p) || _off.Contains(p!.SteamID) || !_mem.TryGetValue(p.SteamID, out var m)) return HookResult.Continue;
        var now = DateTime.UtcNow;
        if ((now - m.Fight).TotalSeconds > Config.AnswerForSeconds || (now - m.Answered).TotalSeconds < Config.SecondsBetweenLines) return HookResult.Continue;
        var text = info.ArgString.Trim().Trim('"').Trim().ToLowerInvariant();
        if (text == "" || text[0] is '!' or '/') return HookResult.Continue;
        var words = text.Split(new[] { ' ', ',', '.', '!', '?', '\'', '"', ':', ';', '-' }, StringSplitOptions.RemoveEmptyEntries);
        if (Pick(_lines.Answers.FirstOrDefault(x => words.Any(w => x.Words.Contains(w)))?.Lines) is not { } line) return HookResult.Continue;
        m.Answered = now;
        Say(p.SteamID, m, line, 1.3f);
        return HookResult.Continue;
    }

    [ConsoleCommand("css_bottalk", "Bot chat on or off for yourself")]
    [CommandHelper(whoCanExecute: CommandUsage.CLIENT_ONLY)]
    public void TalkCommand(CCSPlayerController? p, CommandInfo cmd)
    {
        if (!Human(p)) return;
        bool on = _off.Remove(p!.SteamID);
        if (!on) _off.Add(p.SteamID);
        try { File.WriteAllText(OffFile, JsonSerializer.Serialize(_off)); }
        catch (Exception e) { Logger.LogWarning("off.json could not be written: {Error}", e.Message); }
        cmd.ReplyToCommand(on ? " The bots talk to you again. !bottalk turns it off." : " The bots are quiet now. !bottalk turns it back on.");
    }

    [ConsoleCommand("css_bottalk_reload", "Reads lines.json again")]
    [RequiresPermissions("@css/root")]
    public void ReloadCommand(CCSPlayerController? p, CommandInfo cmd) => cmd.ReplyToCommand(ReadLines());
}
