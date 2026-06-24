public interface ISaveLoadUtility
{
    bool TrySave<T>(string relativePath, T data);
    bool TryLoad<T>(string relativePath, out T data);
    T LoadOrDefault<T>(string relativePath, T fallback = default);
    bool Exists(string relativePath);
    void Delete(string relativePath);
}
