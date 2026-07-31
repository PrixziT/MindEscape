using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PlayerBox : MonoBehaviour
    {
        [SerializeField] private Image _avatarImage;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _coinsText;

        public void SetAvatar(Sprite sprite)
        {
            _avatarImage.sprite = sprite;
        }

        public void SetName(string name)
        {
            _nameText.text = name;
        }

        public void SetCoins(int coins)
        {
            _coinsText.text = coins.ToString();
        }
    }
}
