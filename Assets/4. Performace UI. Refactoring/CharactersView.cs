using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharactersView : MonoBehaviour
{
    [SerializeField] private List<Character> _characters;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _updateRate = 0.5f;

    private float _time;

    private void Update()
    {
        if (ShouldSkipUpdate())
            return;

        int count = 0;
        float total = 0f;

        foreach (Character character in _characters)
        {
            if (character == null)
                continue;

            count++;
            total += character.Value;
        }

        float average = count > 0 ? total / count : 0f;
        _text.SetText(BuildCharacterDisplayString(average, count));
    }

    private bool ShouldSkipUpdate()
    {
        _time += Time.deltaTime;

        if (_time < _updateRate)
            return true;

        _time = 0f;
        return false;
    }

    private string BuildCharacterDisplayString(float average, int count)
    {
        return $"Characters: {count} Average value: {average:F2}";
    }
}
