using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UIElements;

namespace PuckShared
{
    /// <summary>
    /// Read access to UIMinimap's rows (Puck.UI, B1494+).
    ///
    /// UIMinimap keeps KeyedElementList&lt;PlayerBody, PlayerRow&gt; playerRows where PlayerRow is a
    /// *private* record struct (Root, Body, PlayerElement, NumberLabel), plus KeyedElementList&lt;Puck&gt;
    /// puckRows and KeyedElementList&lt;Stick, VisualElement&gt; stickRows. The lists expose their backing
    /// Dictionary through <c>Rows</c>, which is also a non-generic IDictionary, so the rows can be
    /// enumerated without naming the private type. Reflection handles are cached; this runs at 120 Hz.
    /// </summary>
    internal static class PuckMinimap
    {
        public struct PlayerRow
        {
            public PlayerBody PlayerBody;
            /// <summary>Template root: translated to the player's position by the game.</summary>
            public VisualElement Root;
            /// <summary>"Body" element: rotated to the player's heading by the game; carries the icon image.</summary>
            public VisualElement Body;
            /// <summary>"Player" element: carries the team / isLocalPlayer USS classes.</summary>
            public VisualElement PlayerElement;
            public Label NumberLabel;
        }

        private static FieldInfo _playerRowsField, _puckRowsField, _stickRowsField;
        private static readonly Dictionary<Type, PropertyInfo> _rowsProperties = new Dictionary<Type, PropertyInfo>();
        private static PropertyInfo _rowRoot, _rowBody, _rowPlayerElement, _rowNumberLabel;
        private static bool _resolved;

        private static void Resolve()
        {
            if (_resolved) return;
            _resolved = true;
            _playerRowsField = AccessTools.Field(typeof(UIMinimap), "playerRows");
            _puckRowsField = AccessTools.Field(typeof(UIMinimap), "puckRows");
            _stickRowsField = AccessTools.Field(typeof(UIMinimap), "stickRows");
            if (_playerRowsField == null) Debug.LogWarning("[PuckMinimap] UIMinimap.playerRows not found; minimap mods are inert");
        }

        private static IDictionary RowsOf(FieldInfo listField, UIMinimap minimap)
        {
            if (listField == null || minimap == null) return null;
            object list = listField.GetValue(minimap);
            if (list == null) return null;
            Type listType = list.GetType();
            if (!_rowsProperties.TryGetValue(listType, out var rowsProperty))
            {
                rowsProperty = listType.GetProperty("Rows");
                _rowsProperties[listType] = rowsProperty;
            }
            return rowsProperty?.GetValue(list) as IDictionary;
        }

        /// <summary>Local player's team the way UIView.LocalTeam computes it.</summary>
        public static PlayerTeam LocalTeam
        {
            get
            {
                var local = PlayerRegistry.LocalPlayer;
                return local ? local.Team : PlayerTeam.None;
            }
        }

        public static IEnumerable<PlayerRow> PlayerRows(UIMinimap minimap)
        {
            Resolve();
            var rows = RowsOf(_playerRowsField, minimap);
            if (rows == null) yield break;
            foreach (DictionaryEntry entry in rows)
            {
                var body = entry.Key as PlayerBody;
                object row = entry.Value;
                if (body == null || row == null) continue;
                if (_rowRoot == null)
                {
                    Type rowType = row.GetType();
                    _rowRoot = rowType.GetProperty("Root");
                    _rowBody = rowType.GetProperty("Body");
                    _rowPlayerElement = rowType.GetProperty("PlayerElement");
                    _rowNumberLabel = rowType.GetProperty("NumberLabel");
                }
                yield return new PlayerRow
                {
                    PlayerBody = body,
                    Root = _rowRoot?.GetValue(row) as VisualElement,
                    Body = _rowBody?.GetValue(row) as VisualElement,
                    PlayerElement = _rowPlayerElement?.GetValue(row) as VisualElement,
                    NumberLabel = _rowNumberLabel?.GetValue(row) as Label,
                };
            }
        }

        /// <summary>Puck → template root. The dot itself is the child with USS class "minimapPuck", painted by generateVisualContent.</summary>
        public static IEnumerable<KeyValuePair<Puck, VisualElement>> PuckRows(UIMinimap minimap)
        {
            Resolve();
            var rows = RowsOf(_puckRowsField, minimap);
            if (rows == null) yield break;
            foreach (DictionaryEntry entry in rows)
            {
                var puck = entry.Key as Puck;
                var element = entry.Value as VisualElement;
                if (puck != null && element != null) yield return new KeyValuePair<Puck, VisualElement>(puck, element);
            }
        }

        /// <summary>Stick → the "minimapStick" element (its parent is the translated root).</summary>
        public static IEnumerable<KeyValuePair<Stick, VisualElement>> StickRows(UIMinimap minimap)
        {
            Resolve();
            var rows = RowsOf(_stickRowsField, minimap);
            if (rows == null) yield break;
            foreach (DictionaryEntry entry in rows)
            {
                var stick = entry.Key as Stick;
                var element = entry.Value as VisualElement;
                if (stick != null && element != null) yield return new KeyValuePair<Stick, VisualElement>(stick, element);
            }
        }

        public static VisualElement GetElement(UIMinimap minimap, string fieldName)
        {
            return minimap == null ? null : AccessTools.Field(typeof(UIMinimap), fieldName)?.GetValue(minimap) as VisualElement;
        }
    }
}
