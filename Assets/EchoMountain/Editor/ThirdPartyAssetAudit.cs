using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace EchoMountain.EditorTools
{
    public static class ThirdPartyAssetAudit
    {
        public static void PrepareAndPrune()
        {
            RiderPresentationAssets.Create();
            Prune();
        }

        private static readonly string[] PruneFolders =
        {
            "Assets/ThirdParty/Ultimate Nature Pack by Quaternius",
            "Assets/ThirdParty/Cozy-Winter-Props-Unity6-URP-1.0"
        };

        [MenuItem("Echo Mountain/Audit and prune unused nature and winter packs")]
        public static void Prune()
        {
            string[] roots = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/EchoMountain" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Concat(new[] { "Assets/EchoMountain/Scenes/SunsetBasin.unity", "Assets/EchoMountain/Scenes/PhysicsLabRider.unity" })
                .Concat(AssetDatabase.GetAllAssetPaths().Where(path => path.StartsWith("Assets/EchoMountain/Resources/", StringComparison.Ordinal)))
                .Distinct().ToArray();
            var active = new HashSet<string>(AssetDatabase.GetDependencies(roots, true), StringComparer.Ordinal);
            string reportFolder = "Logs/Dec7-QA";
            Directory.CreateDirectory(reportFolder);
            File.WriteAllLines(reportFolder + "/asset-roots.txt", roots.OrderBy(path => path));
            File.WriteAllLines(reportFolder + "/asset-allowlist.txt", active.OrderBy(path => path));
            var deleted = new List<string>();
            foreach (string folder in PruneFolders)
            {
                if (!AssetDatabase.IsValidFolder(folder)) continue;
                string prefix = folder + "/";
                string[] files = AssetDatabase.GetAllAssetPaths()
                    .Where(path => path.StartsWith(prefix, StringComparison.Ordinal) && !AssetDatabase.IsValidFolder(path)).ToArray();
                if (!files.Any(active.Contains))
                {
                    if (!AssetDatabase.DeleteAsset(folder)) throw new IOException("Could not delete unused pack " + folder);
                    deleted.AddRange(files);
                }
                else
                {
                    foreach (string path in files.Where(path => !active.Contains(path)))
                    {
                        if (!AssetDatabase.DeleteAsset(path)) throw new IOException("Could not delete unused asset " + path);
                        deleted.Add(path);
                    }
                }
            }
            AssetDatabase.Refresh();
            File.WriteAllLines(reportFolder + "/deleted-assets.txt", deleted.OrderBy(path => path));
            string[] missing = active.Where(path => File.Exists(path) &&
                    new[] { ".unity", ".prefab", ".mat", ".asset" }.Contains(Path.GetExtension(path)))
                .SelectMany(path => Regex.Matches(File.ReadAllText(path), @"guid: ([0-9a-f]{32})")
                    .Cast<Match>().Select(match => (path, guid: match.Groups[1].Value)))
                .Where(reference => !reference.guid.StartsWith("0000000000000000", StringComparison.Ordinal) &&
                    string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(reference.guid)))
                .Select(reference => reference.path + " -> " + reference.guid).Distinct().ToArray();
            File.WriteAllLines(reportFolder + "/missing-active-guids.txt", missing);
            if (missing.Length > 0) throw new InvalidOperationException("Active assets have missing GUIDs. See audit report.");
            Debug.Log($"THIRD_PARTY_AUDIT roots={roots.Length} allowlist={active.Count} deleted={deleted.Count} missingGuids={missing.Length}");
        }
    }
}
