# Contributing

Thanks for your interest. This project is a personal portfolio piece, but
constructive contributions are welcome.

## Ground rules

- Be respectful in issues and pull requests.
- Keep changes focused. One topic per pull request makes review tractable.
- Match the existing code style. The project uses standard C# conventions and
  the file layout described in `README.md`.
- Do not commit binaries that already have a CC0 or MIT source available
  elsewhere. The `Tools/` folder is gitignored on purpose.
- Do not commit personal Chess.com usernames, API keys, or other secrets.

## Reporting bugs

Open an issue with:

1. A clear description of what you observed and what you expected.
2. The Unity Editor version, the operating system, and the rendering pipeline
   you are using.
3. Reproduction steps. If you can, attach a short screen recording.
4. Console output for any exception, copied as text rather than a screenshot.

## Suggesting improvements

Open a discussion issue before sending a large pull request. The project has a
specific aesthetic direction documented in `Assets/_Project/Shared/Settings`
(palette, post-processing profile, scene structure); proposals that diverge
from it will be evaluated against that direction.

## Setting up a dev environment

1. Install Unity 6 (6000.5.0f1) or the version recorded in `ProjectSettings/ProjectVersion.txt`.
2. Clone the repository.
3. Run the companion FastAPI backend locally (see its own repository).
4. Provide a Piper binary and a French voice model under `Tools/piper/piper/`.
5. Open the project in Unity and let packages resolve.

## Pull request checklist

Before opening a PR, please confirm:

- [ ] The project still compiles in Unity with zero errors.
- [ ] No personal data, API keys, or local-only paths leaked into committed files.
- [ ] New scenes added to the build settings if needed.
- [ ] No new dependency added to `Packages/manifest.json` without justification
      in the PR description.
- [ ] A short description of the change in the PR body.

## Code style

- Prefer `MonoBehaviour` composition over deep inheritance hierarchies.
- Networking goes through `CoachClient`. Do not introduce alternative
  `UnityWebRequest` sites.
- UI is implemented in UI Toolkit (`.uxml` + `.uss`). Do not introduce IMGUI
  or Canvas-based UI for new screens.
- Scene-to-scene navigation goes through `SceneRouter` so the fade overlay
  stays consistent.
- Audio output for voice goes through `TtsBridge`. Do not invoke speech engines
  directly from scene controllers.

## Licensing of contributions

By submitting a contribution, you agree that your work is licensed under the
MIT license already in this repository.
