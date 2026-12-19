using System;
using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    [Serializable]
    public struct SkinOption
    {
        public string skinName;
        public Color color;
        public int requiredScore;
    }

    /// <summary>
    /// Lets players cycle and equip weapon/viewmodel color skins unlocked by best score (PRD Stretch).
    /// </summary>
    public class SkinSelectorUI : MonoBehaviour
    {
        private const string SelectedSkinPrefKey = "Blockbreak_SelectedSkin";

        [SerializeField] private Renderer[] targetRenderers;
        [SerializeField] private TMP_Text skinLabelText;
        [SerializeField] private SkinOption[] skins =
        {
            new SkinOption { skinName = "Default", color = Color.white, requiredScore = 0 },
            new SkinOption { skinName = "Cobalt", color = new Color(0.2f, 0.55f, 1f), requiredScore = 500 },
            new SkinOption { skinName = "Crimson", color = new Color(0.95f, 0.2f, 0.25f), requiredScore = 1500 },
            new SkinOption { skinName = "Gold", color = new Color(1f, 0.8f, 0.15f), requiredScore = 3000 }
        };

        private int _selectedIndex;
        private MaterialPropertyBlock _propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
            _selectedIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedSkinPrefKey, 0), 0, Mathf.Max(0, skins.Length - 1));
        }

        private void Start()
        {
            ApplySkin(_selectedIndex);
        }

        public void NextSkin()
        {
            if (skins == null || skins.Length == 0) return;
            _selectedIndex = (_selectedIndex + 1) % skins.Length;
            ApplySkin(_selectedIndex);
        }

        public void PreviousSkin()
        {
            if (skins == null || skins.Length == 0) return;
            _selectedIndex = (_selectedIndex - 1 + skins.Length) % skins.Length;
            ApplySkin(_selectedIndex);
        }

        private void ApplySkin(int index)
        {
            if (skins == null || skins.Length == 0) return;

            SkinOption skin = skins[index];
            int bestScore = SaveSystem.Load().bestRunScore;
            bool unlocked = bestScore >= skin.requiredScore;

            if (skinLabelText != null)
            {
                skinLabelText.text = unlocked
                    ? skin.skinName
                    : $"{skin.skinName} (Locked: {skin.requiredScore} pts)";
            }

            if (!unlocked) return;

            PlayerPrefs.SetInt(SelectedSkinPrefKey, index);
            PlayerPrefs.Save();

            if (targetRenderers == null) return;
            foreach (Renderer r in targetRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, skin.color);
                r.SetPropertyBlock(_propBlock);
            }
        }
    }
}
