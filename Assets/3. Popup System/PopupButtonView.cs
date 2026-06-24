using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _label;

    public void Setup(string label, Action callback)
    {
        _label.SetText(label);
        _button.onClick.RemoveAllListeners();

        if (callback != null)
            _button.onClick.AddListener(() => callback.Invoke());
    }
}
