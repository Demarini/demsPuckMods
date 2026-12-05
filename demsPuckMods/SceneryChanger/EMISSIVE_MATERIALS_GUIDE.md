# Emissive Materials & Bloom for SceneryLoader Bundles

How to make surfaces glow in Puck — neon signs, lightbulbs, screens, LEDs, anything that should look brighter than the scene around it.

## How "glow" works here

Puck's URP pipeline gives you two ingredients:

- **HDR framebuffer + tonemapping** — colors above `1.0` get tonemapped to bright-clipping pixels on screen. That's the "white-center, color-fringed" hot look.
- **Bloom** — a post-process that finds those bright pixels and bleeds them outward, producing the soft halo around a lightbulb. Without bloom you get bright-clipped pixels with no surrounding glow.

You need both for the full effect. The Shader Graph below gives you the bright surface; the Volume gives you the halo.

## Important: don't use URP/Lit's Emission slot

Puck's URP build strips the `_EMISSION` shader variant of URP/Lit (no game content needs it, Unity removes unused variants). At runtime, setting Emission on a stock URP/Lit material does nothing. Use the Shader Graph below instead, which routes the HDR color through Base Color — that path works fine.

## Choose Lit or Unlit first — this matters more than it sounds

Before creating the Shader Graph, decide whether your surface should be **Lit** or **Unlit**. Wrong choice here causes a specific bug: the glow disappears when bright lights (like the rink's directional sun) hit the surface.

- **Unlit** — the HDR color goes straight to the framebuffer with no math applied. Brightness is constant regardless of any scene lights. Use this for **lightbulbs, LED screens, neon signs, glowsticks, filaments** — anything that's *itself* a light source, since real bulbs don't get brighter or dimmer because the sun came out.
- **Lit** — the HDR color is multiplied by scene lighting (`base × lighting`). Use this only when the surface should *also* react to scene lights — e.g. frosted glass over a bulb where you want the glass surface itself to show shadows and shading. With Lit, when a directional light hits the surface, the multiplication either tonemaps down (reducing relative glow) or overflows the half-float framebuffer past 65,504 (renders as nothing). Either way the glow visibly weakens or disappears when the sun is up.

If in doubt: **Unlit**. It's the right answer for most "emissive" objects.

## Part 1 — Shader Graph for HDR color

One shader, one-time setup. Reuse for any number of materials.

1. **Project → Create → Shader Graph → URP → Unlit Shader Graph** (or **Lit Shader Graph** if you decided above that you want the surface to also react to lighting). Name it e.g. `UnlitHDRColor`.
2. Double-click the asset to open the graph editor.
3. **Blackboard** (top-left): click `+` → **Color**. Name it whatever — e.g. `HDR Color`.
4. With the property selected, in the **Graph Inspector → Node Settings** (top-right):
   - **Mode**: change from `Default` to **HDR** — this is the critical step; without it the HDR intensity gets clamped at bundle time.
   - **Reference**: set to a clean explicit name like `_HDRColor` (otherwise Unity generates a GUID-suffixed name that can drift between editor and runtime).
5. **Drag the property** from the Blackboard into the graph area to create a node.
6. **Connect** the property's output to the **Base Color** input on the Fragment master node.
7. **Top-left: Save Asset**.

Make a material from it:

8. Right-click the shader graph asset → **Create → Material**.
9. Select the material — the inspector now shows your HDR Color property with an HDR color picker.
10. Pick a color. Drag the **Intensity** slider up — `+3 EV` (~8×) for soft glow, `+5 EV` (~32×) for strong glow.
11. Drop the material on your mesh.

### Don't crank intensity past ~+14 EV

That puts the value past 65,500, which overflows URP's `R16G16B16A16_FLOAT` framebuffer to infinity and renders as nothing. `+3` to `+6` is the sweet spot for most uses.

## Part 2 — Bloom Volume for halos

The HDR color above gets you a bright surface. The Volume below adds the halo bleeding out from it.

In your prefab:

1. Add an empty child GameObject. Name it e.g. `PostProcessing`.
2. **Add Component → Rendering → Volume** — search for "Volume". **Pick the one whose tooltip mentions URP / Volume Framework.** Do NOT pick "Post-process Volume" — that's the old PPv2 package which Puck doesn't ship.
3. On the Volume:
   - **Mode**: `Global`
   - **Weight**: `1`
   - **Priority**: `10` (higher wins if there are multiple volumes)
4. **Project → Create → Volume Profile** (NOT "Post-process Profile"). Name it e.g. `BloomProfile`.
5. Assign the profile to the Volume's **Profile** field.
6. With the profile selected, click **Add Override → Post-processing → Bloom**.
7. **Tick the override checkboxes** to the LEFT of each property you want to control (Intensity, Threshold, Scatter, Tint). **A value that looks set but doesn't have the checkbox ticked is ignored.**
8. Recommended starting values:
   - **Intensity**: `0.3`
   - **Threshold**: `1.0` (only HDR pixels contribute — non-emissive surfaces stay halo-free)
   - **Scatter**: `0.5–0.7` (higher = wider, softer halo)
   - **Tint**: white
9. Save the prefab.

## Part 3 — Bundle packaging

- **Save the prefab** after dropping the material on the mesh. Editor preview will look fine without saving; the bundle build pulls from the saved asset.
- The Shader Graph and the VolumeProfile are referenced by the prefab, so Unity auto-packs them as dependencies — you don't need to explicitly assign them to the bundle. Don't assign them to a *different* bundle, or you'll need both bundles loaded at runtime.
- Rebuild bundle, redeploy to `<PuckInstall>\Plugins\SceneryLoader\AssetBundles\<bundle>`.

## Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| Surface looks normal-bright, not glowing | HDR Mode on property is `Default` | Set Mode to `HDR` in the property's Node Settings |
| Surface is plain white (when you set red) | Reference name mismatch — material's stored value not reaching shader | Set property Reference to a clean explicit name like `_HDRColor` |
| In-editor preview looks right, in-game it doesn't | Prefab wasn't saved after material assignment | Save the prefab, rebundle |
| Bright surface but no halo | Volume isn't contributing — usually wrong type or unticked checkboxes | Verify it's URP `Volume` not PPv2 `Post-process Volume`; tick override checkboxes |
| `Player.log` says `The referenced script (UnityEngine.Rendering.PostProcessing.PostProcessVolume) on this Behaviour is missing!` | You used the old PPv2 `Post-process Volume` component | Remove it; add a URP `Volume` instead |
| Glow turns to nothing past intensity ~14 EV | HDR framebuffer overflow | Stay in `+3` to `+6` range, or `+8` for very strong glow |
| Glow disappears when the rink's directional light is bright | Shader Graph is Lit, so HDR is multiplied by lighting — either tonemaps small or overflows | Switch the Shader Graph to Unlit (Graph Settings → Material) |
