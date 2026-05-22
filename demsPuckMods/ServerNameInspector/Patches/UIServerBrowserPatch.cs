using HarmonyLib;
using ServerNameInspector.Utilities;
using System;
using UnityEngine;

namespace ServerNameInspector.Patches
{
    [HarmonyPatch(typeof(UIServerBrowser), "SetServerPreviewData")]
    static class UIServerBrowser_SetServerPreviewData_Postfix
    {
        static void Postfix(EndPoint endPoint, ServerPreviewData previewData)
        {
            if (previewData == null || endPoint == null) return;
            try
            {
                ServerNameDumper.Dump(endPoint, previewData);
            }
            catch (Exception e)
            {
                Debug.LogError($"[ServerNameInspector] dump failed: {e}");
            }
        }
    }
}
