
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Serialization;

public class Serializer<T> where T : ISerializable, new()
{
    private const char Delimiter = '|';

    public string ToCSV(List<T> objects)
    {
        StringBuilder sb = new StringBuilder();

        foreach (ISerializable obj in objects)
        {
            string[] values = obj.ToCSV();

            foreach (string value in values)
            {
                if (value.Contains(Delimiter) ||
                    value.Contains('\n') ||
                    value.Contains('\r'))
                {
                    throw new System.Exception(
                        "Podatak sadrzi nedozvoljene znakove.");
                }
            }

            string line = string.Join(Delimiter.ToString(), values);
            sb.AppendLine(line);
        }

        return sb.ToString();
    }

    public List<T> FromCSV(IEnumerable<string> lines)
    {
        List<T> objects = new List<T>();

        foreach (string line in lines)
        {
            string[] csvValues = line.Split(Delimiter);

            T obj = new T();

            obj.FromCSV(csvValues);

            objects.Add(obj);
        }

        return objects;
    }
}
