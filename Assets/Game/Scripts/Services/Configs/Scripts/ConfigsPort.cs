using VContainer;
using System;
using System.Reflection;
public class ConfigsPort
{
    [Inject] IConfigReader dataReader;
    [Inject] DataProvider dataProvider;
    public void ReadData()
    {
        dataReader.ReadDataFromConfigs();
    }
    public T GetData<T>()where T:class
    {
        Type targetType = typeof(T);
        var fields = dataProvider.GetType().GetFields(BindingFlags.Public | 
                                       BindingFlags.NonPublic | 
                                       BindingFlags.Instance);
        
        foreach (var field in fields)
        {
            if (field.FieldType == targetType || 
                targetType.IsAssignableFrom(field.FieldType))
            {
                return field.GetValue(dataProvider) as T;
            }
        }
        
        return null;
    }
}