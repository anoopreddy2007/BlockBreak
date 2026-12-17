#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Core;
using Blockbreak.Player;
using Blockbreak.Rooms;
using Blockbreak.Weapons;

namespace Blockbreak.Editor
{
    /// <summary>
    /// One-click Editor builder that creates a playable Greybox Test Scene (PRD Week 1).
    /// </summary>
    public static class BlockbreakSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/GreyboxTest.unity";

        [MenuItem("Blockbreak/Build Greybox Test Scene")]
        public static void BuildGreyboxTestScene()
        {
            BlockbreakEditorSetup.GenerateDefaultAssets();
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            new GameObject("GameManager").AddComponent<GameManager>();

            BuildEnvironment();
            BuildPlayer();
            BuildTargetDummies();

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            Debug.Log($"[Blockbreak] Built Greybox Test Scene at {ScenePath}. Press Play to test!");
        }

        private static void BuildEnvironment()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(4f, 1f, 4f);

            Vector3[] coverPositions =
            {
                new Vector3(-5f, 1f, 6f),
                new Vector3(5f, 1f, 6f),
                new Vector3(0f, 1f, 12f)
            };

            for (int i = 0; i < coverPositions.Length; i++)
            {
                GameObject cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cover.name = $"Cover_{i + 1}";
                cover.transform.position = coverPositions[i];
                cover.transform.localScale = new Vector3(2.5f, 2f, 1f);
            }

            GameObject jumpPad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            jumpPad.name = "JumpPad";
            jumpPad.transform.position = new Vector3(-6f, 0.15f, 0f);
            jumpPad.transform.localScale = new Vector3(2f, 0.3f, 2f);
            jumpPad.GetComponent<Collider>().isTrigger = true;
            jumpPad.AddComponent<JumpPad>();
        }

        private static void BuildPlayer()
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1.1f, -6f);

            player.AddComponent<CharacterController>();
            PlayerMovement movement = player.AddComponent<PlayerMovement>();
            PlayerLook look = player.AddComponent<PlayerLook>();
            player.AddComponent<PlayerHealth>();
            player.AddComponent<PlayerAudio>();

            GameObject pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 0.75f, 0f);

            GameObject shakeHolder = new GameObject("ScreenShake");
            shakeHolder.transform.SetParent(pivot.transform, false);
            shakeHolder.AddComponent<ScreenShake>();

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            mainCam.transform.SetParent(shakeHolder.transform, false);
            mainCam.transform.localPosition = Vector3.zero;
            mainCam.transform.localRotation = Quaternion.identity;

            GameObject holderObj = new GameObject("WeaponHolder");
            holderObj.transform.SetParent(mainCam.transform, false);
            holderObj.transform.localPosition = new Vector3(0.25f, -0.22f, 0.45f);
            holderObj.AddComponent<WeaponHolder>();
            holderObj.AddComponent<WeaponSway>();

            GameObject smgObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            smgObj.name = "SMG_Viewmodel";
            smgObj.transform.SetParent(holderObj.transform, false);
            smgObj.transform.localScale = new Vector3(0.08f, 0.1f, 0.45f);
            Object.DestroyImmediate(smgObj.GetComponent<Collider>());
            Weapon smgWeapon = smgObj.AddComponent<Weapon>();

            WeaponData smgData = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/_Project/ScriptableObjects/Weapons/SMG.asset");
            if (smgData != null)
            {
                SerializedObject so = new SerializedObject(smgWeapon);
                so.FindProperty("data").objectReferenceValue = smgData;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            SerializedObject lookSo = new SerializedObject(look);
            lookSo.FindProperty("playerBody").objectReferenceValue = player.transform;
            lookSo.FindProperty("cameraPivot").objectReferenceValue = pivot.transform;
            lookSo.FindProperty("playerCamera").objectReferenceValue = mainCam;
            lookSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject moveSo = new SerializedObject(movement);
            moveSo.FindProperty("cameraPivot").objectReferenceValue = pivot.transform;
            moveSo.FindProperty("playerLook").objectReferenceValue = look;
            moveSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildTargetDummies()
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                dummy.name = $"TargetDummy_{i + 1}";
                dummy.transform.position = new Vector3((i - 1) * 4f, 1f, 15f);
                dummy.AddComponent<Health>();
                dummy.AddComponent<TargetDummy>();
            }
        }
    }
}
#endif
