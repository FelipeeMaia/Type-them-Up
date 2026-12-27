using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TypemUp.UI
{
    public class SkinTile : MonoBehaviour
    {
        [SerializeField] Button _button;
        [SerializeField] Image _frame;
        [SerializeField] Image _ship;
        [SerializeField] TMP_Text _status;
        [SerializeField] GameObject _coin;

        [Header("Colors")]
        [SerializeField] Color _priceColor = Color.yellow;
        [SerializeField] Color _ownedColor = Color.white;

        public void SetUp(ShipSkin skin, Action onClick)
        {
            _ship.sprite = skin.Ship;
            _button.onClick.AddListener(() => onClick());
        }

        public void Refresh(ShipSkin skin, bool selected, bool owned, bool equipped)
        {
            _frame.color = skin.Color;
            _frame.enabled = selected;
            _coin.SetActive(!owned);
            _status.color = owned ? _ownedColor : _priceColor;
            if (owned)
                _status.SetText(equipped ? "IN USE" : "OWNED");
            else
                _status.SetText("{0}", skin.Price);
        }
    }
}
