using UnityEngine;

public class GameplayEntity : MonoBehaviour
{
    [SerializeField] private GameplayEntitiesTracker _tracker;

    private void OnEnable()
    {
        if (_tracker != null)
            _tracker.Register(this);
    }

    private void OnDisable()
    {
        if (_tracker != null)
            _tracker.Unregister(this);
    }

    private void OnDestroy()
    {
        if (_tracker != null)
            _tracker.Unregister(this);
    }
}
