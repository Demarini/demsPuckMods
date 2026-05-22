using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace ServerNameInspector.Utilities
{
    internal static class ServerNameDumper
    {
        private static readonly object _lock = new object();
        private static string _path;

        private static string GetPath()
        {
            if (_path == null)
            {
                _path = Path.Combine(Application.dataPath, "..", "server_name_dump.txt");
            }
            return _path;
        }

        public static void Dump(EndPoint endPoint, ServerPreviewData data)
        {
            string name = data.name ?? string.Empty;

            var head = new StringBuilder();
            int take = Math.Min(name.Length, 12);
            for (int i = 0; i < take; i++)
            {
                if (i > 0) head.Append(' ');
                head.Append("U+").Append(((int)name[i]).ToString("X4"));
            }

            string visible = name
                .Replace("​", "[ZWSP]")
                .Replace("‌", "[ZWNJ]")
                .Replace("‍", "[ZWJ]")
                .Replace("﻿", "[BOM]")
                .Replace("⁠", "[WJ]")
                .Replace(" ", "[NBSP]")
                .Replace("⠀", "[BRAILLE]")
                .Replace("\t", "[TAB]");

            string line = string.Format(
                "{0} | {1,15}:{2,-5} | {3,2}/{4,-2} | [{5}] | {6}",
                DateTime.Now.ToString("HH:mm:ss"),
                endPoint.ipAddress, endPoint.port,
                data.players, data.maxPlayers,
                head, visible);

            lock (_lock)
            {
                File.AppendAllText(GetPath(), line + Environment.NewLine, Encoding.UTF8);
            }
        }
    }
}
