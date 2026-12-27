using System;
using System.Collections.Generic;
using UnityEngine;

namespace TypemUp
{
    // Knows which skins exist, which ones the player owns and which one is in use.
    public class SkinCollection : MonoBehaviour
    {
        public const string UnlockAllKey = "TypemUp.UnlockAllSkins";

        private const string OwnedKey = "TypemUp.Skin.Owned.";
        private const string EquippedKey = "TypemUp.Skin.Equipped";

        [SerializeField] Wallet _wallet;
        [Tooltip("Shop order. The first one is the ship every player starts with.")]
        [SerializeField] ShipSkin[] _skins;

        public IReadOnlyList<ShipSkin> Skins => _skins;
        public ShipSkin Equipped { get; private set; }

        public event Action<ShipSkin> OnEquipped;

        private void Awake()
        {
            string id = PlayerPrefs.GetString(EquippedKey, "");
            var saved = Array.Find(_skins, skin => skin.Id == id);
            Equipped = saved != null && IsOwned(saved) ? saved : _skins[0];
        }

        public bool IsOwned(ShipSkin skin)
        {
#if UNITY_EDITOR
            if (UnityEditor.EditorPrefs.GetBool(UnlockAllKey, false))
                return true;
#endif
            return skin.Price == 0 || PlayerPrefs.GetInt(OwnedKey + skin.Id, 0) == 1;
        }

        public bool TryBuy(ShipSkin skin)
        {
            if (IsOwned(skin) || !_wallet.TrySpend(skin.Price))
                return false;

            PlayerPrefs.SetInt(OwnedKey + skin.Id, 1);
            Equip(skin);
            return true;
        }

        public void Equip(ShipSkin skin)
        {
            if (skin == Equipped || !IsOwned(skin))
                return;

            Equipped = skin;
            PlayerPrefs.SetString(EquippedKey, skin.Id);
            PlayerPrefs.Save();
            OnEquipped?.Invoke(skin);
        }
    }
}
