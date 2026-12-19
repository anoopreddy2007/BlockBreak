#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Core;
using Blockbreak.Rooms;

namespace Blockbreak.Editor
{
    /// <summary>
    /// Generates starter prefabs (TargetDummy, RoomDoor, JumpPad, Pickups) in Assets/_Project/Prefabs/.
    /// </summary>
    public static class BlockbreakPrefabBuilder
    {
        private const string PrefabsRoot = "Assets/_Project/Prefabs";

        [MenuItem("Blockbreak/Generate Starter Prefabs")]
        public static void GenerateStarterPrefabs()
        {
            if (!AssetDatabase.IsValidFolder(PrefabsRoot))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Prefabs");
            }

            SavePrimitivePrefab("TargetDummy", PrimitiveType.Capsule, go =>
            {
                go.AddComponent<Health>();
                go.AddComponent<TargetDummy>();
            });

            SavePrimitivePrefab("RoomDoor", PrimitiveType.Cube, go =>
            {
                go.transform.localScale = new Vector3(4f, 3.5f, 0.4f);
                go.AddComponent<RoomDoor>();
            });

            SavePrimitivePrefab("JumpPad", PrimitiveType.Cube, go =>
            {
                go.transform.localScale = new Vector3(2f, 0.3f, 2f);
                go.GetComponent<Collider>().isTrigger = true;
                go.AddComponent<JumpPad>();
            });

            SavePrimitivePrefab("Pickup_Health", PrimitiveType.Cube, go =>
            {
                go.transform.localScale = Vector3.one * 0.5f;
                go.GetComponent<Collider>().isTrigger = true;
                Pickup pickup = go.AddComponent<Pickup>();
                SetPickupType(pickup, PickupType.Health, 25f);
            });

            SavePrimitivePrefab("Pickup_Ammo", PrimitiveType.Cube, go =>
            {
                go.transform.localScale = Vector3.one * 0.5f;
                go.GetComponent<Collider>().isTrigger = true;
                Pickup pickup = go.AddComponent<Pickup>();
                SetPickupType(pickup, PickupType.Ammo, 30f);
            });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Blockbreak] Generated starter prefabs in Assets/_Project/Prefabs/.");
        }

        private static void SavePrimitivePrefab(string name, PrimitiveType type, System.Action<GameObject> configure)
        {
            GameObject temp = GameObject.CreatePrimitive(type);
            temp.name = name;
            configure?.Invoke(temp);

            string path = $"{PrefabsRoot}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
        }

        private static void SetPickupType(Pickup pickup, PickupType type, float amount)
        {
            var so = new SerializedObject(pickup);
            so.FindProperty("pickupType").enumValueIndex = (int)type;
            so.FindProperty("amount").floatValue = amount;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
