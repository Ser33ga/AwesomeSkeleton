public interface ISaveJsonSerialisable
{
    string ToJson<T>(T data);
    T FromJson<T>(string json);
}