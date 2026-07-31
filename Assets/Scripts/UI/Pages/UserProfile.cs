using TMPro;
using UnityEngine;

namespace UI
{
    public class UserProfile : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nameText;

        public void SetName(string name)
        {
            _nameText.text = name;
        }
    }
}
