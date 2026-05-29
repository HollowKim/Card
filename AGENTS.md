# AGENTS.md

## Project

This repository contains a Unity MVP prototype for a Reigns-like modern president survival card game.

The game is a black-comedy survival card game, not a serious political simulator.

Core concept:

> A president survival card game for an age with no correct answers.

The player becomes the president of a fictional modern country, makes left/right decisions, manages four stats, and tries to survive a 48-turn term.

## Authoritative Design Documents

Before implementing or changing gameplay, read:

- `docs/reigns_president_step2_to_10_design.md`

Design documents are the source of truth for:

- stats
- cards
- endings
- status effects
- tone
- content restrictions
- MVP scope

## Core Stats

Use exactly these four stats:

- `people`: 국민
- `market`: 시장
- `security`: 안보
- `trust`: 신뢰

Initial values:

```csharp
people = 50;
market = 50;
security = 50;
trust = 50;
```

Valid range:

```text
0 <= stat <= 100
```

If a stat reaches 0 or below, trigger the corresponding low-stat ending. If a stat reaches 100 or above, trigger the corresponding high-stat ending.

## Game Tone

The tone should be:

- modern social satire
- black comedy
- fictional modern country
- slightly exaggerated
- readable and playful
- not a direct political statement

Avoid:

- real politicians
- real parties
- real countries as direct targets
- real-world partisan framing
- overly serious news-like writing
- one-sided moral choices

Every card should create a dilemma.

The main review question is:

> Is this choice genuinely worth thinking about?

## MVP Scope

Do not overbuild.

The MVP needs:

- card display
- left/right choices
- stat changes
- turn progression
- status effects
- ending detection
- restart
- simple debug display
- separated data files

The MVP does not need:

- backend
- login
- save system
- monetization
- animation polish
- sound
- localization framework
- online ranking
- complex meta-progression

## Unity Architecture

Separate game logic from UI.

Preferred structure:

```text
Assets/ReignsPresident/Scripts/
  Game/
    ReignsTypes.cs
    ReignsConstants.cs
    ReignsEngine.cs
    CardSelector.cs
  Data/
    CardDatabase.cs
    EndingDatabase.cs
    StateEffectDatabase.cs
  UI/
    ReignsGameBootstrap.cs
    ReignsGameView.cs
```

Game rules should live under `Scripts/Game`.
Card, ending, and status effect content should live under `Scripts/Data`.
UI scripts should not contain hardcoded gameplay data beyond layout labels.

## Data Rules

Cards must use stable IDs.

Prefix rules:

- `TUT`: tutorial/opening
- `ECO`: market/economy
- `POP`: people/society
- `SEC`: security/diplomacy
- `TRU`: trust/politics
- `SAT`: satire/random
- `AI`: AI meta
- `END`: ending
- `STA`: status effect

## Quality Bar

Before finishing a task:

- verify C# syntax
- fix compiler-visible errors
- ensure the project can open in Unity
- check that a full run can end by stat failure or 48-turn success
- report changed files and remaining TODOs

## Do Not

Do not invent a different game concept.
Do not rename the four core stats.
Do not turn the game into a serious policy simulator.
Do not put real-world party politics into card text.
Do not hardcode cards inside UI components.
Do not add unnecessary dependencies unless they clearly help the MVP.
