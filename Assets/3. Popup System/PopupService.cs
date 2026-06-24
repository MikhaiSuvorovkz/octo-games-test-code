using System.Collections.Generic;
using UnityEngine;

public class PopupService : MonoBehaviour
{
    [SerializeField] private PopupView _popupPrefab;
    [SerializeField] private Transform _popupRoot;

    private PopupView _activePopup;

    public PopupView Show(string title, string body, IReadOnlyList<PopupButtonData> buttons)
    {
        if (_activePopup == null)
            _activePopup = Instantiate(_popupPrefab, _popupRoot);

        _activePopup.Show(title, body, buttons);
        return _activePopup;
    }
}
