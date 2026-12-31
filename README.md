# Patch NiceBillTab's Apparel Insulation

This mod fixes a bug in Andromeda's Nice*Tab mods, causing insulation protection values to be miscalculated when using Fahrenheit.

For example, a Synthread T-shirt in vanilla RimWorld provides 8.7F cold insulation and 4F heat insulation.
The Nice*Tab mods report these values correctly for Celsius and Kelvin, but a bug causes it to be reported as 40.7 and 36.0 respectively in Fahrenheit.

**You only need this mod if you are using Fahrenheit units.**

Mods currently supported:

* NiceBillTab
* NiceInventoryTab

Neither mod is required, and a warning will be issued in the developer console if it makes no changes.
That can happen if you don't have either mod installed or if Andromeda has applied the fix to their mods.
In this case, you should consider removing this mod.

**It is safe to add or remove this mod at any time; this mod makes no changes to your save files.**

You must load the Harmony mod and any of the Nice*Tab mods before this one.
RimWorld will force this configuration, so you shouldn't need to worry about load order.

## Use of Artificial Intelligence

* No Artificial Intelligence was used when writing the code within this mod.
* Artificial Intelligence was used during creation of the mod's preview and icon artwork.
  I'm a cybersecurity specialist and software engineer, not a graphic designer.

## Set up and build

1. Install [Visual Studio Code](https://code.visualstudio.com/) and the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
   Choose the SDK, not just the runtime.
   Open a new terminal and run `dotnet --list-sdks`; a `10.0.x` SDK should be listed.
2. Open the `rimworld-patch-nicebilltab-insulation` folder in VS Code and accept the recommended [Microsoft C# extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp), or install it from Extensions by searching for `ms-dotnettools.csharp`.
3. In the VS Code terminal, run the command below, or use **Terminal > Run Build Task** (`Ctrl+Shift+B` on Windows) to run the default Debug task.
   The first build needs internet access to restore the NuGet references; the game itself is not needed for compilation.

```sh
dotnet build src/PatchNBTApparelInsulation.csproj -c Debug -v Detailed
```

RimWorld 1.7 targets .NET 10 (`net10.0`).
The project pins [RimRef 1.7.5041](https://www.nuget.org/packages/Krafs.Rimworld.Ref/1.7.5041) for reproducible builds.
Those packages are compile-time references, not DLLs to include in the mod deployment.
Since this mod is patching another mod, it also requires Harmony to do so.
The project references [Lib.Harmony.Thin](https://nuget.org/packages/Lib.Harmony.Thin).
Like RimRef, Harmony is not included in the mod deployment.
The Harmony Mod is required for use.

The build stages the following installable folder.
A Debug build places a matching `.pdb` next to each DLL.
`About.xml` describes the mod, and [the folder rules in `LoadFolders.xml`](https://rimworldwiki.com/wiki/Modding_Tutorials/Mod_folder_structure) tell each game version to load its own DLL.

```text
mod/PatchNBTApparelInsulation/
├── 1.7/Assemblies/PatchNBTApparelInsulation.dll
├── 1.7/Assemblies/PatchNBTApparelInsulation.pdb (Debug builds only)
├── About/About.xml
└── LoadFolders.xml
```

## VS Code tasks

Close RimWorld before running a task. Use **Terminal > Run Task** to pick one by name.

| Task | What it does |
| --- | --- |
| **Build Debug** (default) | Builds and deploys both DLLs, both portable PDBs, and the mod metadata. Use this for breakpoints. |
| **Build Release** | Builds and deploys both DLLs and the metadata without generating PDBs. Removes this mod's stale PDBs from staging and deployment if you previously ran Debug. |
| **Clean** | Deletes the entire deployed `Mods/PatchNBTApparelInsulation` folder, the project's `src/bin` and `src/obj`, and the generated DLLs/PDBs in `mod/PatchNBTApparelInsulation`. It leaves the source code, mod metadata, and other mods. |

## Install and verify in RimWorld

### Automatic deployment

Close RimWorld, then run a build task.
After both targets succeed, the build copies the selected configuration's files into:

```text
C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\PatchNBTApparelInsulation
```

The build prints `RimWorld mod deployed to ...` on success.
Neither build task touches other mods.
If the configured `Mods` folder is missing, the build stages the files and warns that deployment was skipped.

For a different Steam library or OS, pass the path to the existing local `Mods` directory, not to `PatchNBTApparelInsulation` itself.
In Steam, find it under **RimWorld > Manage > Browse local files**.
On macOS, also look inside the game app bundle via **Show Package Contents** if `Mods` is not beside the app ([RimWorld Wiki folder guide](https://rimworldwiki.com/wiki/Modding_Tutorials/Mod_folder_structure)).

```sh
dotnet build src/PatchNBTApparelInsulation.csproj -c Debug -v Detailed "-p:RimWorldModsDir=D:\Steam Library\steamapps\common\RimWorld\Mods"
```

Set `RimWorldGameDir` instead to override the game root for all tasks; the `Mods` directory defaults to its `Mods` subfolder.
To build without deploying, add `-p:DeployRimWorldMod=false`.
On non-Windows systems, deployment is off unless you set a path.
If Windows denies writes under `Program Files (x86)`, build with the stage-only flag and copy `mod/PatchNBTApparelInsulation` into `Mods` with File Explorer.

## If something doesn't work

* **SDK is missing:** If `dotnet` isn't found or the build can't target .NET 10, confirm the SDK installation with `dotnet --list-sdks`, then close and reopen VS Code so it picks up your updated `PATH`.
* **NuGet restore fails:** Confirm that the terminal can reach NuGet.org and that the NuGet source is enabled with `dotnet nuget list source`.
  To change the 1.7 reference after an update, edit the pinned version in the project to the [RimRef package](https://www.nuget.org/packages/Krafs.Rimworld.Ref) for your game build, then rebuild and retest.
  You may need to update Harmony as well.
* **Mod isn't listed:** Check that `About.xml` sits directly under `Mods/PatchNBTApparelInsulation/About`, and that you copied the mod payload, not the whole VS Code project.

## Release Checklist

1. [ ] Increment version number in [PatchNBTApparelInsulation.csproj](src/PatchNBTApparelInsulation.csproj)
2. [ ] Copy new version number to [About.xml](mod/PatchNBTApparelInsulation/About/About.xml)
3. [ ] Update [Changelog.md](mod/PatchNBTApparelInsulation/About/Changelog.md)
4. [ ] Update this Readme, the Steam Workshop description, and [About.xml](mod/PatchNBTApparelInsulation/About/About.xml) description if needed
5. [ ] Build & Deploy Release version
   * [ ] Verify the PDB was not deployed
   * [ ] Verify the DLL is stamped with the correct version numbers
6. [ ] Upload to the Steam Workshop using RimWorld Mod menu
7. [ ] Copy changelog entry to Steam Workshop

## Licensing & Trademarks

This is an independent project unaffiliated with Andromeda or Ludeon.
The mod is licensed under the GNU Lesser General Public License 2.1 (LGPL-2.1-only).
