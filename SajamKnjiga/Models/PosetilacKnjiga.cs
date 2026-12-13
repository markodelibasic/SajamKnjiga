
using SajamKnjiga.Serialization;

namespace SajamKnjiga.Models;

public class PosetilacKnjiga : ISerializable
{
    public int PosetilacId { get; set; }

    public int KnjigaId { get; set; }

    public PosetilacKnjiga()
    {
    }

    public PosetilacKnjiga(int posetilacId, int knjigaId)
    {
        PosetilacId = posetilacId;
        KnjigaId = knjigaId;
    }

    public void FromCSV(string[] values)
    {
        PosetilacId = int.Parse(values[0]);
        KnjigaId = int.Parse(values[1]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            PosetilacId.ToString(),
            KnjigaId.ToString()
        };

        return csvValues;
    }
}
