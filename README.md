# BotTrashTalk

Bots talk to the player they just fought on a CS2 server. Only that player sees it.

**[Download BotTrashTalk 1.0.0](https://github.com/naknemo/cs2-bot-trash-talk/releases/tag/v1.0.0)**

- The line fits how the fight ended: a headshot, a knife, a last bit of health, not a scratch, a streak.
- The bot answers when the player writes back, for example "lucky" or "gg".
- `!bottalk` turns it off for yourself, and that is remembered.

## Install

1. You need [CounterStrikeSharp](https://docs.cssharp.dev/docs/guides/getting-started.html). Built against API 1.0.376 and tested on 1.0.380.
2. Unzip into your server's `csgo` folder. The plugin lands in `addons/counterstrikesharp/plugins/BotTrashTalk`.
3. Restart the server.

## Config

The config file is created on the first start: `addons/counterstrikesharp/configs/plugins/BotTrashTalk/BotTrashTalk.json`. Restart the server after a change.

| Setting | Default | What it does |
|---|---|---|
| `ChancePercent` | 40 | How often a fight with a bot gets a line |
| `SecondsBetweenLines` | 6 | Shortest time between two lines for the same player |
| `AnswerPlayers` | true | Bots answer chat |
| `AnswerForSeconds` | 90 | How long after a fight the bot still answers |
| `GreetOnFirstFight` | true | A greeting the first time a player meets a bot |

Every line is in `addons/counterstrikesharp/data/BotTrashTalk/lines.json`. Change them or add your own, then type `css_bottalk_reload` (needs `@css/root`). `{0}` in a line is the health that was left, or the length of the streak.

## Good to know

- **Beta.** Tested on a test server with bots, not with real players yet. Please open an issue if something is wrong.
- Written with AI (Claude).
- There is also a version for CS:GO, CS:Source and CS 1.6: [cs-classic-server-plugins](https://github.com/naknemo/cs-classic-server-plugins).
- To build it yourself: `dotnet build src` with the .NET 10 SDK.
- More free plugins: [cs2-server-plugins](https://github.com/naknemo/cs2-server-plugins).

## Support the project

BotTrashTalk is free. If it helps your server, you can [donate](https://naknemo.cc/donate/).

MIT licence.
