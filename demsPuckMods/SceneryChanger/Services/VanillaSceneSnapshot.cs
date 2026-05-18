using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SceneryChanger.Services
{
    /// <summary>
    /// Records the pre-load state of mutated global render settings and toggled GameObjects/lights/probes
    /// so an unload can restore vanilla rink visibility without us having to re-create anything.
    ///
    /// Snapshot semantics: the first call to <see cref="Capture"/> after a vanilla scene load wins.
    /// Subsequent loads (e.g. switching from scene A to scene B without unloading first) reuse the
    /// existing snapshot so we still restore back to true vanilla, not to "vanilla as it looked after
    /// scene A's tweaks were applied."
    /// </summary>
    public static class VanillaSceneSnapshot
    {
        public static bool HasSnapshot { get; private set; }

        private static Material _skybox;
        private static AmbientMode _ambientMode;
        private static Color _ambientLight;
        private static float _ambientIntensity;
        private static Light _sun;
        private static DefaultReflectionMode _defaultReflectionMode;
        private static Texture _customReflection;
        private static float _reflectionIntensity;

        private struct ObjectSnap { public GameObject go; public bool wasActive; }
        private struct LightSnap { public Light light; public bool enabled; public float intensity; public float shadowStrength; public LightShadows shadows; }
        private struct ProbeSnap { public ReflectionProbe probe; public bool enabled; }
        private struct RendererSnap { public Renderer renderer; public bool enabled; }

        private static readonly List<ObjectSnap> _objects = new List<ObjectSnap>(64);
        private static readonly List<LightSnap> _lights = new List<LightSnap>(16);
        private static readonly List<ProbeSnap> _probes = new List<ProbeSnap>(16);
        private static readonly List<RendererSnap> _renderers = new List<RendererSnap>(64);

        public static void Capture()
        {
            if (HasSnapshot) return;

            _skybox = RenderSettings.skybox;
            _ambientMode = RenderSettings.ambientMode;
            _ambientLight = RenderSettings.ambientLight;
            _ambientIntensity = RenderSettings.ambientIntensity;
            _sun = RenderSettings.sun;
            _defaultReflectionMode = RenderSettings.defaultReflectionMode;
            _reflectionIntensity = RenderSettings.reflectionIntensity;
            // Use customReflectionTexture (Texture-typed) instead of the obsolete customReflection
            // (Cubemap-typed) — the obsolete getter throws ArgumentException when the underlying
            // reflection isn't a Cubemap, which kills our coroutine before we even reach RemoveHangar.
            try { _customReflection = RenderSettings.customReflectionTexture; }
            catch (Exception e) { Debug.LogWarning($"[Snapshot] customReflectionTexture read warning: {e.Message}"); _customReflection = null; }

            HasSnapshot = true;
            Debug.Log($"[Snapshot] Captured: skybox='{(_skybox != null ? _skybox.name : "<null>")}' ambientMode={_ambientMode} sun='{(_sun != null ? _sun.name : "<null>")}' defaultRefl={_defaultReflectionMode}");
        }

        public static void TrackDeactivation(GameObject go)
        {
            if (!HasSnapshot || go == null) return;
            if (!go.activeSelf) return;
            _objects.Add(new ObjectSnap { go = go, wasActive = true });
        }

        public static void TrackLightModification(Light l)
        {
            if (!HasSnapshot || l == null) return;
            for (int i = 0; i < _lights.Count; i++)
                if (_lights[i].light == l) return;
            _lights.Add(new LightSnap
            {
                light = l,
                enabled = l.enabled,
                intensity = l.intensity,
                shadowStrength = l.shadowStrength,
                shadows = l.shadows,
            });
        }

        public static void TrackProbeModification(ReflectionProbe p)
        {
            if (!HasSnapshot || p == null) return;
            for (int i = 0; i < _probes.Count; i++)
                if (_probes[i].probe == p) return;
            _probes.Add(new ProbeSnap { probe = p, enabled = p.enabled });
        }

        public static void TrackRendererModification(Renderer r)
        {
            if (!HasSnapshot || r == null) return;
            for (int i = 0; i < _renderers.Count; i++)
                if (_renderers[i].renderer == r) return;
            _renderers.Add(new RendererSnap { renderer = r, enabled = r.enabled });
        }

        public static void Restore()
        {
            if (!HasSnapshot)
            {
                Debug.Log("[Snapshot] Restore called but no snapshot active; skipping.");
                return;
            }

            int reactivated = 0;
            for (int i = 0; i < _objects.Count; i++)
            {
                var s = _objects[i];
                if (s.go != null && s.wasActive)
                {
                    s.go.SetActive(true);
                    reactivated++;
                }
            }

            int lightsRestored = 0;
            for (int i = 0; i < _lights.Count; i++)
            {
                var s = _lights[i];
                if (s.light == null) continue;
                s.light.enabled = s.enabled;
                s.light.intensity = s.intensity;
                s.light.shadowStrength = s.shadowStrength;
                s.light.shadows = s.shadows;
                lightsRestored++;
            }

            int probesRestored = 0;
            for (int i = 0; i < _probes.Count; i++)
            {
                var s = _probes[i];
                if (s.probe == null) continue;
                s.probe.enabled = s.enabled;
                probesRestored++;
            }

            int renderersRestored = 0;
            for (int i = 0; i < _renderers.Count; i++)
            {
                var s = _renderers[i];
                if (s.renderer == null) continue;
                s.renderer.enabled = s.enabled;
                renderersRestored++;
            }

            RenderSettings.skybox = _skybox;
            RenderSettings.ambientMode = _ambientMode;
            RenderSettings.ambientLight = _ambientLight;
            RenderSettings.ambientIntensity = _ambientIntensity;
            RenderSettings.sun = _sun;
            RenderSettings.defaultReflectionMode = _defaultReflectionMode;
            RenderSettings.reflectionIntensity = _reflectionIntensity;
            try { RenderSettings.customReflectionTexture = _customReflection; }
            catch (Exception e) { Debug.LogWarning($"[Snapshot] customReflectionTexture restore warning: {e.Message}"); }

            DynamicGI.UpdateEnvironment();

            Debug.Log($"[Snapshot] Restored: reactivated={reactivated} lights={lightsRestored} probes={probesRestored} renderers={renderersRestored}");
            Clear();
        }

        public static void Clear()
        {
            _objects.Clear();
            _lights.Clear();
            _probes.Clear();
            _renderers.Clear();
            _skybox = null;
            _sun = null;
            _customReflection = null;
            HasSnapshot = false;
        }
    }
}
