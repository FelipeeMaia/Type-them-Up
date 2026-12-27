using UnityEngine;

namespace TypemUp
{
    // Everything that changes when the player picks another ship. Looks only: no skin plays better.
    [CreateAssetMenu(menuName = "TypemUp/Ship Skin")]
    public class ShipSkin : ScriptableObject
    {
        [Tooltip("Saved on the device. Changing it makes players lose the skin.")]
        [SerializeField] string _id;
        [SerializeField] string _displayName;
        [Tooltip("Zero means every player already owns it.")]
        [SerializeField, Min(0)] int _price;

        [Header("Ship")]
        [SerializeField] Sprite _ship;
        [SerializeField] Sprite _flash;
        [SerializeField] Color _color = Color.cyan;

        [Header("Shot")]
        [SerializeField] Sprite _shot;
        [SerializeField] Color _shotTint = Color.white;
        [SerializeField] Color _shotGlow = Color.cyan;
        [SerializeField] Vector2 _shotScale = Vector2.one;

        [Header("Defeat")]
        [Tooltip("Pieces thrown when the ship is destroyed. Optional.")]
        [SerializeField] Sprite _debris;

        public string Id => _id;
        public string DisplayName => _displayName;
        public int Price => _price;
        public Sprite Ship => _ship;
        public Sprite Flash => _flash;
        public Color Color => _color;
        public Sprite Shot => _shot;
        public Color ShotTint => _shotTint;
        public Color ShotGlow => _shotGlow;
        public Vector2 ShotScale => _shotScale;
        public Sprite Debris => _debris;
    }
}
