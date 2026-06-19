# Chess Coach — Unity Frontend

A 3D immersive chess training experience. This Unity 6 project is the visual
and interactive front-end for a local AI-assisted chess coach.

It connects to a self-hosted FastAPI backend that imports your online games,
analyses them with Stockfish, builds your repertoire, generates puzzles from
your blunders, and explains mistakes via a locally running LLM. The backend
lives in its own repository:
**[jeremie0342/coach_chess](https://github.com/jeremie0342/coach_chess)**.

The frontend organises the experience around five distinct concepts living in
a single Unity project, navigable from a central hub.

## Concepts

**Living Coach.** A polyhedral entity floats in a quiet void and greets you
with the day's status — number of repertoire cards due, puzzles to solve,
top weaknesses — delivered as a spoken sentence via a local neural text-to-speech
engine.

**Lab.** Pick any analysed game and replay it. Pieces dissolve into particles,
travel in an arc, and recompose on the destination square. Blunders pulse the
destination red and the coach comments out loud. Tactical motifs (missed
forks, pins, allowed forks) are drawn as glowing arcs between the attacker and
the squares involved. A timeline of coloured ticks below the board summarises
every move quality at a glance.

**The Tape.** Your entire chess history rendered as a horizontal scrollable
timeline of glowing markers, one per game. Colour by result, size by ply
count, vertical red shards above games with blunders, an Elo river beneath.
Hover for game details, click to jump into the Lab on that game.

**Constellation.** Your style as five stars arranged in a pentagon (the
brightness of each star is your score on that dimension), your weaknesses
orbiting around them as planets (colour shifts from cyan to red with severity),
and your Elo as a river running underneath. A camera slowly orbits the
centerpiece; drag to take manual control, scroll to zoom.

**Mission Control.** Play a real game against Stockfish from any starting
position. Click a piece, click a destination square. A floating evaluation
bar and a coach feed panel update in real time as moves are played.

## Architecture

```
Unity 6 (URP)                  Python 3.x / FastAPI
    |                                |
    |  REST + X-API-Key              |
    | -----------------------------> |
    |                                |--- PostgreSQL (games, moves, repertoire)
    |                                |--- Redis-compatible queue
    |                                |--- Stockfish (deep analysis)
    |                                +--- Local LLM (coach comments)
    |
    +-- Piper neural TTS (local subprocess) for voice
```

The Unity client never talks directly to a chess server or an LLM. Everything
goes through the backend, which is responsible for caching, queuing, and
authenticating with the upstream chess service.

## Stack

- Engine: Unity 6 (6000.5.0f1), Universal Render Pipeline
- Networking: `UnityWebRequest` with `Newtonsoft.Json`
- Input: Unity Input System package
- UI: UI Toolkit (UXML + USS)
- Model import: Unity glTFast for GLB chess piece meshes
- TTS: Piper (rhasspy/piper) as an external subprocess
- Post-processing: URP Volume with Bloom, Vignette, Film Grain

## Project layout

```
Assets/_Project/
  Scenes/
    Boot.unity                 - health check + scene routing entry point
    Hub_LivingCoach.unity      - Living Coach concept
    Lab_Analysis.unity         - Lab concept
    Tape_Timeline.unity        - The Tape concept
    Constellation.unity        - Constellation concept
    MissionControl.unity       - Mission Control concept
  Concepts/
    LivingCoach/
    AnalysisLab/
    TheTape/
    Constellation/
    MissionControl/
  Shared/
    Api/CoachClient.cs         - REST client singleton
    Board/                     - BoardController, PieceSpawner, PieceView, chess prefabs
    Settings/                  - StyleConfig (palette, post-process profile)
    Tts/TtsBridge.cs           - Piper invoker with system-TTS fallback
    Polish/FadeOverlay.cs      - scene transitions
    SceneRouter.cs
    Bootstrap.cs
```

## Requirements

- Unity 6 (6000.5.0f1) or newer
- The companion FastAPI backend running locally on `127.0.0.1:8765`
  ([jeremie0342/coach_chess](https://github.com/jeremie0342/coach_chess))
- Piper binary and a voice model installed under `Tools/piper/piper/`
  (Piper releases: `https://github.com/rhasspy/piper/releases`,
   voice models: `https://huggingface.co/rhasspy/piper-voices`)

## Local setup

1. Clone the repository.
2. Open the project in Unity. First import takes several minutes while the URP,
   glTFast, and Input System packages resolve.
3. Provide a Piper binary and a voice model in `Tools/piper/piper/` (the
   `Tools/` folder is intentionally gitignored — these binaries are not
   redistributed from this repo).
4. Adjust the API key in `CoachClient` to match the one configured on your
   backend.
5. Make sure the backend responds on `http://127.0.0.1:8765/health`.
6. Open `Assets/_Project/Scenes/Boot.unity` and press Play.

## Configuration

Two values in the Unity Inspector are intentionally project-local:

- `CoachClient.baseUrl` — defaults to `http://127.0.0.1:8765`
- `CoachClient.apiKey` — must match the backend's `COACH_API_KEY`

Override them directly on the `CoachClient` GameObject inside the `Boot` scene.

## Build settings

The six scenes must be present in the Build Settings list in this order so the
scene router can navigate between them:

```
0  Boot
1  Hub_LivingCoach
2  Lab_Analysis
3  Tape_Timeline
4  Constellation
5  MissionControl
```

## Credits

- Chess piece meshes: pjhanzlik on OpenGameArt — CC0
  (`https://opengameart.org/content/chess`)
- Piper TTS and the `fr_FR-siwis-medium` voice — MIT / CC0
- All source code in this repository is released under the MIT license
  (see `LICENSE`).

## Contributing

See `CONTRIBUTING.md`.
