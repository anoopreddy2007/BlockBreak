#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Weapons;

namespace Blockbreak.Editor
{
    /// <summary>
    /// Editor utility to generate default WeaponData and BotData ScriptableObjects in one click.
    /// </summary>
    public static class BlockbreakEditorSetup
    {
        private const string WeaponsRoot = "Assets/_Project/ScriptableObjects/Weapons";
        private const string BotsRoot = "Assets/_Project/ScriptableObjects/Bots";

        [MenuItem("Blockbreak/Generate Default ScriptableObjects")]
        public static void GenerateDefaultAssets()
        {
            EnsureFolder(WeaponsRoot);
            EnsureFolder(BotsRoot);

            CreateOrUpdateAsset<WeaponData>($"{WeaponsRoot}/SMG.asset", w =>
            {
                w.weaponName = "SMG";
                w.fireMode = FireMode.Auto;
                w.damage = 20f;
                w.headshotMultiplier = 2.0f;
                w.range = 100f;
                w.pelletsPerShot = 1;
                w.fireRateRPM = 720f;
                w.magazineSize = 30;
                w.startingReserveAmmo = 180;
                w.reloadTime = 1.3f;
                w.hipfireSpreadDegrees = 1.8f;
                w.scopedSpreadDegrees = 0.5f;
                w.recoilPitch = 0.9f;
                w.recoilYawRandom = 0.4f;
                w.supportsScope = true;
                w.scopedFov = 70f;
            });

            CreateOrUpdateAsset<WeaponData>($"{WeaponsRoot}/Shotgun.asset", w =>
            {
                w.weaponName = "Shotgun";
                w.fireMode = FireMode.Semi;
                w.damage = 14f;
                w.headshotMultiplier = 1.6f;
                w.range = 45f;
                w.pelletsPerShot = 8;
                w.fireRateRPM = 78f;
                w.magazineSize = 6;
                w.startingReserveAmmo = 36;
                w.reloadTime = 1.7f;
                w.hipfireSpreadDegrees = 5.5f;
                w.scopedSpreadDegrees = 3.6f;
                w.recoilPitch = 3.2f;
                w.recoilYawRandom = 0.9f;
                w.supportsScope = true;
                w.scopedFov = 75f;
            });

            CreateOrUpdateAsset<WeaponData>($"{WeaponsRoot}/Sniper.asset", w =>
            {
                w.weaponName = "Sniper";
                w.fireMode = FireMode.Semi;
                w.damage = 85f;
                w.headshotMultiplier = 2.5f;
                w.range = 180f;
                w.pelletsPerShot = 1;
                w.fireRateRPM = 48f;
                w.magazineSize = 5;
                w.startingReserveAmmo = 25;
                w.reloadTime = 2.0f;
                w.hipfireSpreadDegrees = 4.2f;
                w.scopedSpreadDegrees = 0.05f;
                w.recoilPitch = 4.0f;
                w.recoilYawRandom = 0.25f;
                w.supportsScope = true;
                w.scopedFov = 38f;
            });

            CreateOrUpdateAsset<BotData>($"{BotsRoot}/Grunt.asset", b =>
            {
                b.botName = "Grunt";
                b.archetype = BotArchetype.Grunt;
                b.scoreValue = 100;
                b.moveSpeed = 5.5f;
                b.detectionRange = 35f;
                b.preferredAttackRange = 18f;
                b.stopDistance = 8f;
                b.damage = 10f;
                b.attackCooldown = 0.95f;
                b.reactionDelay = 0.35f;
                b.inaccuracyDegrees = 5.0f;
            });

            CreateOrUpdateAsset<BotData>($"{BotsRoot}/Rusher.asset", b =>
            {
                b.botName = "Rusher";
                b.archetype = BotArchetype.Rusher;
                b.scoreValue = 150;
                b.moveSpeed = 7.5f;
                b.detectionRange = 40f;
                b.preferredAttackRange = 9f;
                b.stopDistance = 1.8f;
                b.damage = 18f;
                b.attackCooldown = 1.2f;
                b.reactionDelay = 0.2f;
                b.dashSpeed = 16f;
                b.dashDuration = 0.35f;
                b.meleeRange = 2.2f;
            });

            CreateOrUpdateAsset<BotData>($"{BotsRoot}/SniperBot.asset", b =>
            {
                b.botName = "Sniper";
                b.archetype = BotArchetype.Sniper;
                b.scoreValue = 200;
                b.moveSpeed = 3.5f;
                b.detectionRange = 55f;
                b.preferredAttackRange = 45f;
                b.stopDistance = 28f;
                b.damage = 28f;
                b.attackCooldown = 2.1f;
                b.reactionDelay = 0.6f;
                b.inaccuracyDegrees = 1.5f;
            });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Blockbreak] Generated default WeaponData and BotData ScriptableObjects.");
        }

        private static void CreateOrUpdateAsset<T>(string assetPath, Action<T> configure) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                configure(asset);
                AssetDatabase.CreateAsset(asset, assetPath);
            }
            else
            {
                configure(asset);
                EditorUtility.SetDirty(asset);
            }
        }

        private static void EnsureFolder(string assetFolderPath)
        {
            string normalized = assetFolderPath.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(normalized))
            {
                return;
            }

            string parent = Path.GetDirectoryName(normalized)?.Replace('\\', '/');
            string folderName = Path.GetFileName(normalized);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
#endif
