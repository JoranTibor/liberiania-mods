# Contributing

Thanks for wanting to help! These mods are made for the Eco server **Liberiania [Sv Liber]** and shared with everyone.

## Reporting a bug or idea
- Use the issue forms (**Bug report** or **Idea or request**). One bug or idea per issue.
- For a server that does not start: add the `error CS` lines from the server log and your Eco version.
- Never post passwords, tokens, server keys or IP addresses of players.
- A bug in Eco itself goes to the official tracker: https://github.com/StrangeLoopGames/EcoIssues

## Changing code
1. Fork the repository and make a branch.
2. Change the files in `mods/<ModName>/` (on a server they live in `Mods/UserCode/<ModName>/`).
3. Check it compiles against the `Eco.ReferenceAssemblies` NuGet package of the Eco version the mod is for (0 errors).
   The Eco mod compiler only loads a small set of system assemblies: do **not** use `System.Text.Json`; settings use Eco's `PluginConfig<T>`.
4. Do not give a chat command a shortcut equal to its name (the server will not start).
5. Raise the version (x.y.Z fix, x.Y.0 feature) in the `.cs` header and add a changelog line to the mod's README.
6. Open a pull request and fill in the checklist.

## Other modders' work
Add-ons build on other mods but never include their files. Credit the original mod and maker (with links) at the top of the `.cs` file, in the README and on mod.io, and add the original as a dependency.

## Releases
Releases are published on mod.io: https://mod.io/g/eco/u/jorantibor. This repository follows the same version numbers.

## Questions
Ask in our Discord: https://discord.gg/sQHU6FVXKV
