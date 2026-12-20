# oni-hat-lights

An Oxygen Not Included mod that gives a Duplicant a small light while they wear a skill hat. It is
for darkness mods that have no per-Duplicant light option. A Duplicant with no hat gives off no
light of their own.

**How it works:**

Every Duplicant gets a `Light2D`, the same component a floor lamp or a shine bug uses, so darkness
mods that read a cell's lux (`Grid.LightIntensity`) or reveal fog of war from light treat it as a
normal lamp. The light is on only while all of these are true:

- The Duplicant has a skill hat equipped (`MinionResume.CurrentHat`). Duplicants without a hat, and
  dead ones, are dark.
- The hat is drawn in the Duplicant's current animation frame (the `snapTo_hat` symbol). Any
  animation that takes the hat off or does not draw it switches the light off, with no list of
  activities to maintain.
- The Duplicant is not asleep (`StaminaMonitor.IsSleeping`). The game still reports the hat as drawn
  while they sleep, and a Duplicant's sleep is interrupted by the lux in their own cell, so the
  light is forced off for the whole sleep.

The light sits at the hat symbol, so the glow comes from the head, and follows it as the animation
moves. If the cell at the hat is solid, which can happen when a Duplicant crawls through a one-cell
tunnel, it falls back to the middle of the Duplicant's own cell, because solid blocks light.
Duplicants who are off screen are judged by their equipped hat alone, since the game does not step
their animations.

**Requirements:**

- .NET 10 SDK.
- Oxygen Not Included installed. If it is not at the default path in the `.csproj`, pass
  `-p:OniManaged="<game folder>\OxygenNotIncluded_Data\Managed"` to `dotnet build`.
- Internet access for the first build, to restore three NuGet packages: `PLib` (the options screen),
  `Lib.Harmony.Ref` (compile-time Harmony, matched to the game's 2.4.2) and
  `ILRepack.Lib.MSBuild.Task`. `ILRepack.targets` merges PLib into `HatLights.dll`, so the mod
  stays a single file.

**Build and deploy:**

    dotnet build -c Release

The build copies `HatLights.dll`, `mod.yaml` and `mod_info.yaml` to
`Documents\Klei\OxygenNotIncluded\mods\Dev\oni-hat-lights`.

**Options:**

The _Options_ button on the mod's entry in the _Mods_ screen sets two values. Both apply the next
time a colony is loaded, and are stored in `config.json` in the mod's folder.

| Option                 | Default | Range    | Meaning                                   |
| ---------------------- | ------- | -------- | ----------------------------------------- |
| Light brightness (lux) | 1000    | 1 - 5000 | Lux in the Duplicant's cell, fading out.  |
| Light range (cells)    | 4       | 1 - 12   | How far it reaches. Solid tiles block it. |

For comparison, a floor lamp is 1000 lux with a range of 4, a shine bug is 1800 lux with a range of
5, and the game calls anything under 500 lux "very low light".

**Check it worked:**

1. Enable _Hat Lights_ in the _Mods_ screen and load a colony with a Duplicant who has a skill hat.
2. Search `Player.log` for `[oni-hat-lights] OnLoad`.
3. Open the _Lights_ overlay. A hatted Duplicant shows a light circle, and one without a hat, or
   one in an animation that does not draw the hat, does not. Hover over a cell beside them to see
   its lux.

**Known limits:**

- Apart from sleep, which activities take the hat off is decided by the game's animations, not by
  this mod. A hat that is baked into an animation rather than drawn as its own symbol is not seen
  coming off.
- Every hat gives the same light. There is no per-skill setting.
- This mod's light adds to any per-Duplicant light that a darkness mod gives, such as Darkness Not
  Excluded's duplicant lights. Turn those off in the darkness mod if you want only this light.
- The light is moved when the Duplicant changes cell, as every moving `Light2D` is, and each
  Duplicant checks its hat symbol once per rendered frame. Both are small for a normal colony.
- The light stays on while a Duplicant eats. The game picks hat variants of the eating animation,
  so it does not treat the hat as taken off.
- Bionic Duplicants have no stamina monitor, so their bedtime power-down mode does not switch the
  hat light off.
- An awake Duplicant wearing a hat next to someone asleep lights the sleeper's cell, as a lamp
  would.
