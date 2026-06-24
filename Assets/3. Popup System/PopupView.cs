using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopupView : MonoBehaviour
{
    private const int MaxButtonsCount = 5;

    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _body;
    [SerializeField] private Transform _buttonsRoot;
    [SerializeField] private PopupButtonView _buttonPrefab;

    private readonly List<PopupButtonView> _spawnedButtons = new List<PopupButtonView>();

    public void Show(string title, string body, IReadOnlyList<PopupButtonData> buttons)
    {
        if (buttons == null)
            throw new ArgumentNullException(nameof(buttons));

        if (buttons.Count < 1 || buttons.Count > MaxButtonsCount)
            throw new ArgumentOutOfRangeException(nameof(buttons), "Popup supports from 1 to 5 buttons.");

        _title.SetText(title);
        _body.SetText(body);

        RebuildButtons(buttons);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void RebuildButtons(IReadOnlyList<PopupButtonData> buttons)
    {
        for (int index = 0; index < _spawnedButtons.Count; index++)
            Destroy(_spawnedButtons[index].gameObject);

        _spawnedButtons.Clear();

        for (int index = 0; index < buttons.Count; index++)
        {
            PopupButtonData buttonData = buttons[index];
            PopupButtonView buttonView = Instantiate(_buttonPrefab, _buttonsRoot);

            buttonView.Setup(buttonData.Label, () =>
            {
                buttonData.Callback?.Invoke();
                Hide();
            });

            _spawnedButtons.Add(buttonView);
        }
    }
}
