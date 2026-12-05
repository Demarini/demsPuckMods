# Emission Rendering Debug — Handoff

**Date:** 2026-05-23
**Status:** Active investigation, paused. Heavy diagnostic instrumentation live in `RinkSceneLoader.cs`.
**Branch:** `tm/defenderBot`

## Origin

A bundle author (r_607) asked why emissive materials on URP/Lit don't visibly glow when loaded as scenery into Puck. Reproducer was set up locally: 3 user-authored cubes added to the `DanceClubFinal` prefab, each with HDR emission. None of them appeared emissive in-game. Investigation expanded into the SceneryLoader pipeline.

## Single confirmed-working configuration

Runtime-spawned debug cube ("cube[1]" — URP-Lit-HDR-Emission, position `(0, 3, 0)`) glows correctly. It's built like this:

```csharp
var shader = Shader.Find("Universal Render Pipeline/Lit");
var mat = new Material(shader);
mat.SetColor("_BaseColor", Color.black);                       // pure black base
mat.SetColor("_EmissionColor", new Color(50f, 0f, 0f, 1f));    // HDR red, intensity 50
mat.EnableKeyword("_EMISSION");
mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
// _EmissionMap left at Unity's default white (or explicitly bound to Texture2D.whiteTexture)
```

This cube renders as bright-red-clipping-to-white-center, courtesy of Puck's tonemapper (the "Locker Room Post Processing" Volume with Tonemapping override). **No bloom is required** — bloom is purely cosmetic glow halo; HDR + tonemapping is what creates the visible "emissive" look. The bloom path we built (`EnsureBloomVolume`) is currently disabled in the call site for that reason.

## What we ruled out

| Hypothesis | Verdict | Evidence |
|---|---|---|
| Bloom not configured | Wrong direction | Disabling bloom entirely, cube[1] still glows; tonemapping handles it |
| Shader variant `_EMISSION` stripped from Puck's runtime URP/Lit | False | cube[1] proves the variant exists and works |
| Companion keyword broadening (`_METALLICSPECGLOSSMAP`, `_OCCLUSIONMAP`) needed for variant selection | False — and probably harmful | Reverted in `RestoreEmissionKeyword` |
| `_EmissionMap` null breaks emission output | Half-true | URP normally defaults null to white, but runtime shader swap can leave the slot empty. Mitigation: bind `Texture2D.whiteTexture` when null (done in `RestoreEmissionKeyword`) |
| Half-float buffer overflow at extreme HDR values (16M+) | Confirmed for some cubes | Original test cubes were at intensity 16,777,220 (max HDR picker drag), which overflows `R16G16B16A16_FLOAT` (max 65,504). Lower values do work. |
| Volume profile assignment using `volume.profile` vs `volume.sharedProfile` | Bug found and fixed | URP reads `sharedProfile`; `profile` is editor-clone-on-demand. Fix: `volume.sharedProfile = profile` |
| Bundle materials' `_BaseColor` being non-black | Doesn't suppress emission on its own | cube[4] (bundle clone with black base override) still didn't glow |
| Bundle materials' emission intensity being too low (~12 vs 50) | Doesn't suppress emission on its own | cube[5] (bundle clone with intensity 50 override) still didn't glow |

## The trap that explains r_607's issue

User assigned a manually-created texture (named `"Untitled"`) to `_EmissionMap` on his bundle cube materials. URP/Lit's emission shader does:

```hlsl
emission = SAMPLE_TEXTURE2D(_EmissionMap, ...).rgb * _EmissionColor;
```

A fresh `Texture2D` created in Unity and saved without painting into it is all-zero pixels. `0 × any_emission_color = 0`. No emission output, regardless of how bright the color is or how high the intensity goes.

**Fix for any bundle author:** in Unity, leave the Emission Map slot **None** (URP uses its built-in white default), or assign an actual white texture / valid emission pattern. Don't create a `Texture2D` asset and assign it without populating its pixels.

## Open mystery — needs follow-up

**Even when overriding the bundle material's `_EmissionMap` to `Texture2D.whiteTexture` at runtime via `new Material(srcMat)` cloning, the cube doesn't glow** (cube[3], cube[4], cube[5], cube[6] — all `new Material(srcMat)` clones). But cube[1] with the same effective property set (URP/Lit + `_EMISSION` keyword + HDR red + white emission map) DOES glow.

The remaining variable is **how the material is constructed**:
- cube[1]: `new Material(Shader.Find("URP/Lit"))` — fresh material, properties set explicitly afterward
- cube[3..6]: `new Material(srcMat)` — clone from bundle material

`new Material(srcMat)` must be propagating some hidden state — possibly compiled shader variant binding, possibly a private texture reference Unity doesn't surface via `GetTexture()`, possibly an internal "is this material from a bundle" flag.

**cube[7] was the next planned test** — explicitly fresh material via `Shader.Find` but with cube[3]'s exact property values (red base color, intensity 50, white emission map). Not yet reported on. If cube[7] glows → cloning is the bug. If it doesn't → red base + low/medium intensity has some unexplained interaction.

## Where the code is

All instrumentation is in `demsPuckMods/SceneryChanger/Services/RinkSceneLoader.cs`. Search for:

- `RestoreEmissionKeyword` — runtime fix-up that forces `_EMISSION` keyword on, sets GI=None, binds `Texture2D.whiteTexture` to `_EmissionMap` if null. Currently active in the load flow.
- `DumpBrightEmissionRenderers` — logs every renderer in staged root with HDR emission > 1.
- `DumpNamedRenderers` — logs renderers whose names start with "Cube"/"TestEmission"/"TestCube".
- `DumpAllMaterialProperties` — full shader-property dump for a single material (used for cube[1] vs cube[3] A/B).
- `EnsureBloomVolume` — defined but **call site is commented out** in `LoadSceneFlow`. Volume + Bloom override was a rabbit hole; tonemapping does the visible work.
- `SpawnEmissionDebugCubes` — spawns 7 runtime debug cubes at `y=3` above origin for live comparison. Should be removed before shipping.

Call site in `LoadSceneFlow` (around line 144–152):

```csharp
RebindShadersToGameRuntime(stagedRoot);
RestoreEmissionKeyword(stagedRoot);
DumpBrightEmissionRenderers(stagedRoot);
DumpNamedRenderers(stagedRoot, "Cube", "TestEmission", "TestCube");
// EnsureBloomVolume(stagedRoot); // disabled — testing whether HDR emission renders without it
SpawnEmissionDebugCubes(stagedRoot);   // <-- remove before shipping
ConfigureMainSun(stagedRoot, info);
```

## To clean up when this is shipped

1. **Delete** `SpawnEmissionDebugCubes` method and its call. Pure diagnostic — spawns cubes children of every loaded scene.
2. **Delete** `DumpBrightEmissionRenderers`, `DumpNamedRenderers`, `DumpAllMaterialProperties` calls (keep methods if you want them as opt-in tools, but no point running every load).
3. **Decide on** `RestoreEmissionKeyword` — the conservative version (force `_EMISSION` keyword on, bind `Texture2D.whiteTexture` when `_EmissionMap` is null) is genuinely useful for bundle authors and worth keeping. It's not a bug, it's a real fix-up. Just make sure the `using UnityEngine.Rendering.Universal;` import stays for the bloom code if it's not deleted.
4. **Decide on** `EnsureBloomVolume` — delete it entirely if you don't want optional bloom for scenery, or keep it as an opt-in via `AssetInformation.json` flag.

## Next steps when you pick it up

1. **Confirm cube[7] outcome** — reload Puck and look at the cube at `(18, 3, 0)`. That tells us whether the issue is `new Material(srcMat)` cloning or something about red base color + emission interaction.
2. **If cloning is the bug:** the right pattern in `RestoreEmissionKeyword` for fixing bundle materials would be to NOT clone, but to construct a fresh material via `Shader.Find` and copy the relevant properties (`_BaseColor`, `_EmissionColor`, `_EmissionMap`, etc.) into it. Then assign that fresh material to the bundle renderer in place of the broken one.
3. **Tell r_607** the answer regardless of #2: "Open your cube material in Unity, find the Emission Map slot, set it to None (clear the texture), save, rebuild bundle. The texture you assigned is empty and zeros out the emission output."
4. **Workflow doc for bundle authors** (for the README): "For emissive materials in scenery bundles, use URP/Lit. Set Emission Color via the HDR picker, drag the Intensity slider to +3 to +6 EV. **Leave the Emission Map slot empty (None).** Don't crank the Intensity slider past +14 EV — values past ~65,500 overflow the HDR framebuffer to Infinity and render as nothing."

## Conversation context

Long debugging session in chat; explored bloom, variant stripping, keyword broadening, profile assignment, base color, intensity, emission map binding, and more before isolating the "Untitled" emission map as r_607's actual blocker. The cube[6]/cube[7] mystery (cloning preserves some hidden bad state) remains unresolved.
