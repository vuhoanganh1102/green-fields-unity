using System.IO;
using System.Linq;
using GreenFields.Core;
using UnityEditor;
using UnityEngine;

namespace GreenFields.Editor
{
    // Farm.asset holds the runtime copy of Balance.json; refresh it whenever the JSON changes.
    internal sealed class BalanceSync : AssetPostprocessor
    {
        const string Json = "Assets/_Project/Data/Balance.json";
        const string Config = "Assets/_Project/Data/Farm.asset";

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (!imported.Contains(Json)) return;
            var config = AssetDatabase.LoadAssetAtPath<FarmConfig>(Config);
            if (!config) return;
            config.SetRules(JsonUtility.FromJson<Balance>(File.ReadAllText(Json)));
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssetIfDirty(config);
        }
    }
}
