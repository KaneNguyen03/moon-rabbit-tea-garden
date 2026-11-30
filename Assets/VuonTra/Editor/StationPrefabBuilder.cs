using System.IO;
using UnityEditor;
using UnityEngine;
using VuonTra.Game;

namespace VuonTra.EditorTools
{
    public static class StationPrefabBuilder
    {
        public const string Folder = "Assets/VuonTra/Art/Garden25D/Stations";
        public const string CatalogPath = "Assets/VuonTra/Content/GameCatalog.asset";

        [MenuItem("VuonTra/Build 2.5D Station Prefabs")]
        public static void Build()
        {
            var settings = AssetDatabase.LoadAssetAtPath<GardenStandSettings>(StandLoopBuilder.SettingsPath);
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>(CatalogPath);
            if (settings == null || catalog == null) return;
            Directory.CreateDirectory(Folder);
            var serialized = new SerializedObject(settings);
            SerializedProperty prefabs = serialized.FindProperty("stationPrefabs");
            prefabs.arraySize = catalog.Stations.Length;
            for (int i = 0; i < catalog.Stations.Length; i++)
            {
                StationData data = catalog.Stations[i];
                SerializedProperty entry = prefabs.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("Id").stringValue = data.Id;
                entry.FindPropertyRelative("Prefab").objectReferenceValue = Prefab(data, settings);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        static StationBillboard Prefab(StationData data, GardenStandSettings settings)
        {
            StationStand look = settings.Station(data.Id);
            var root = new GameObject(data.Id);
            try
            {
                SpriteRenderer art = GardenStand.Renderer("Art", root.transform, GardenStand.ArtOrder);
                GardenStand.Stand(art, look.Art != null ? look.Art : data.Prop, settings.Metres(look));
                StandLoop loop = look.Loop != null ? StandLoop.Bake(root.transform, art, look, settings) : null;
                root.AddComponent<StationBillboard>().Bind(data.Id, art, loop);
                return PrefabUtility.SaveAsPrefabAsset(root, $"{Folder}/{data.Id}.prefab").GetComponent<StationBillboard>();
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
