using UnityEngine;
using Newtonsoft.Json;
public class SaveJsonSerialisable:ISaveJsonSerialisable
{
    public string ToJson<T>(T data)
    {
        return JsonConvert.SerializeObject(data);
    }
    public T FromJson<T>(string json)
    {
        return JsonConvert.DeserializeObject<T>(json);
    }
}