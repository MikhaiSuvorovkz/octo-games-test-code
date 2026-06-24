using System.Collections.Generic;
using UnityEngine;

public class GameplayEntitiesTracker : MonoBehaviour
{
    private readonly HashSet<GameplayEntity> _activeEntities = new();

    public void Register(GameplayEntity entity)
    {
        if (entity == null)
            return;

        _activeEntities.Add(entity);
    }

    public void Unregister(GameplayEntity entity)
    {
        if (entity == null)
            return;

        _activeEntities.Remove(entity);
    }

    public List<GameplayEntity> GetActiveEntities()
    {
        List<GameplayEntity> result = new List<GameplayEntity>(_activeEntities.Count);

        foreach (GameplayEntity entity in _activeEntities)
        {
            if (entity == null || !entity.isActiveAndEnabled)
                continue;

            result.Add(entity);
        }

        return result;
    }
}
