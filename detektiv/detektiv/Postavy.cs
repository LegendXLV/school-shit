using System.Reflection.Metadata;

namespace detektiv;

public class Postavy
{
    private string _jmeno;
    private int _vek;
    private string _alibi;
    private string _osobniUdaje;
    private string _vztah;

    public Postavy(string jmeno, int vek, string alibi, string osobniUdaje, string vztah)
    {
        _jmeno = jmeno;
        _vek = vek;
        _alibi = alibi;
        _osobniUdaje = osobniUdaje;
        _vztah = vztah;
    }

    public string Jmeno
    {
        get => _jmeno;
        set => _jmeno = value;
    }

    public int Vek
    {
        get => _vek;
        set => _vek = value;
    }

    public string OsobniUdaje
    {
        get => _osobniUdaje;
        set => _osobniUdaje = value;
    }

    public string Alibi
    {
        get => _alibi;
        set => _alibi = value;
    }
    
    public string Vztah
    {
        get => _vztah;
        set => _vztah = value;
    }

}