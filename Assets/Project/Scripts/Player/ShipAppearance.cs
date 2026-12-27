using UnityEngine;

namespace TypemUp
{
    // Dresses the player ship with the skin in use.
    public class ShipAppearance : MonoBehaviour
    {
        [SerializeField] SkinCollection _skins;
        [SerializeField] PlayerShooter _shooter;

        [Header("Renderers")]
        [SerializeField] SpriteRenderer _ship;
        [SerializeField] SpriteRenderer _flash;
        [SerializeField] SpriteRenderer _glow;

        public ShipSkin Skin => _skins.Equipped;

        private void OnEnable()
        {
            _skins.OnEquipped += Apply;
        }

        private void OnDisable()
        {
            _skins.OnEquipped -= Apply;
        }

        private void Start()
        {
            Apply(Skin);
        }

        private void Apply(ShipSkin skin)
        {
            _ship.sprite = skin.Ship;
            _flash.sprite = skin.Flash;
            _glow.color = new Color(skin.Color.r, skin.Color.g, skin.Color.b, _glow.color.a);
            _shooter.Skin = skin;
        }
    }
}
