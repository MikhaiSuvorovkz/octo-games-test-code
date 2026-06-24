using System;
using System.IO;
using UnityEngine;

public class JsonSaveLoadUtility : ISaveLoadUtility
{
    private readonly string _rootPath;

    public JsonSaveLoadUtility(string rootPath = null)
    {
        _rootPath = string.IsNullOrWhiteSpace(rootPath)
            ? Application.persistentDataPath
            : rootPath;
    }

    public bool TrySave<T>(string relativePath, T data)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        try
        {
            string fullPath = GetFullPath(relativePath);
            string directoryPath = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directoryPath))
                Directory.CreateDirectory(directoryPath);

            string json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(fullPath, json);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Failed to save data to '{relativePath}'. {exception.Message}");
            return false;
        }
    }

    public bool TryLoad<T>(string relativePath, out T data)
    {
        data = default;

        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        string fullPath = GetFullPath(relativePath);
        if (!File.Exists(fullPath))
            return false;

        try
        {
            string json = File.ReadAllText(fullPath);

            if (string.IsNullOrWhiteSpace(json))
                return false;

            data = JsonUtility.FromJson<T>(json);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Failed to load data from '{fullPath}'. {exception.Message}");
            return false;
        }
    }

    public T LoadOrDefault<T>(string relativePath, T fallback = default)
    {
        return TryLoad(relativePath, out T data) ? data : fallback;
    }

    public bool Exists(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        return File.Exists(GetFullPath(relativePath));
    }

    public void Delete(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return;

        string fullPath = GetFullPath(relativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private string GetFullPath(string relativePath)
    {
        return Path.Combine(_rootPath, relativePath);
    }
}
