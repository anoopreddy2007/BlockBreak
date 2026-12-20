#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Rooms;

namespace Blockbreak.Editor
{
    /// <summary>
    /// Generates a 4-room (3 standard + 1 Boss Room) greybox arena scene (PRD F7).
    /// </summary>
    public static class BlockbreakFullArenaBuilder
    {
        private const string ArenaScenePath = "Assets/_Project/Scenes/MainArena.unity";

        [MenuItem("Blockbreak/Build 3-Room + Boss Arena")]
        public static void BuildFullArena()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            new GameObject("GameManager").AddComponent<GameManager>();
            GameObject checkpointObj = new GameObject("CheckpointManager");
            checkpointObj.AddComponent<CheckpointManager>();

            float roomLength = 26f;
            float roomWidth = 20f;

            for (int i = 0; i < 4; i++)
            {
                bool isBoss = i == 3;
                Vector3 center = new Vector3(0f, 0f, i * (roomLength + 4f));
                CreateRoomBlock(i, isBoss, center, roomWidth, roomLength);
            }

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ArenaScenePath);
            Debug.Log($"[Blockbreak] Built 3-Room + Boss Arena at {ArenaScenePath}. Bake NavMesh and assign bot prefabs to WaveSpawners.");
        }

        private static void CreateRoomBlock(int index, bool isBoss, Vector3 center, float width, float length)
        {
            GameObject root = new GameObject(isBoss ? "Room_04_Boss" : $"Room_0{index + 1}");
            root.transform.position = center;

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(width, 1f, length);
            floor.isStatic = true;

            GameObject triggerObj = new GameObject("RoomTrigger");
            triggerObj.transform.SetParent(root.transform, false);
            BoxCollider trigger = triggerObj.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(width - 2f, 4f, length - 2f);

            RoomController rc = triggerObj.AddComponent<RoomController>();
            WaveSpawner spawner = triggerObj.AddComponent<WaveSpawner>();

            SerializedObject rcSo = new SerializedObject(rc);
            rcSo.FindProperty("roomIndex").intValue = index;
            rcSo.FindProperty("isFinalRoom").boolValue = isBoss;
            rcSo.FindProperty("waveSpawner").objectReferenceValue = spawner;
            rcSo.ApplyModifiedPropertiesWithoutUndo();

            if (!isBoss)
            {
                GameObject doorObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                doorObj.name = "ExitDoor";
                doorObj.transform.SetParent(root.transform, false);
                doorObj.transform.localPosition = new Vector3(0f, 1.75f, length * 0.5f + 1.5f);
                doorObj.transform.localScale = new Vector3(4f, 3.5f, 0.5f);
                doorObj.AddComponent<RoomDoor>();
            }

            if (index == 1 || isBoss)
            {
                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pad.name = "JumpPad";
                pad.transform.SetParent(root.transform, false);
                pad.transform.localPosition = new Vector3(-width * 0.25f, 0.15f, 0f);
                pad.transform.localScale = new Vector3(2f, 0.3f, 2f);
                pad.GetComponent<Collider>().isTrigger = true;
                pad.AddComponent<JumpPad>();
            }
        }
    }
}
#endif
