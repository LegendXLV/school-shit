namespace detektiv;

public class KonsoleHra
{
    private List<Postavy> _podezrely;
    private int _vrahIndex;
    private List<string> _jmena;
    string vstup = "";



    /// <summary>
    /// pro spusteni v mainu
    /// </summary>
    public void Start()
    {
        VytvareniPodezrelych();
        Random rnd = new Random();
        _vrahIndex = rnd.Next(0, 5);
        while (vstup != "k")
        {
            VypisCely();
            Console.WriteLine();
            vstup = Console.ReadLine();
            switch (vstup)
            {
                case "v":
                    Vyslechnout();
                    break;
                case "o":
                    Obvinit();
                    break;
                case "vrah":
                    VypisVraha();
                    break;
                case "s":
                    Stopy();
                    break;
                case "p":
                    OsobniVeci();
                    break;
                default:
                    Console.WriteLine("spatny vyber");
                    break;
            }
        }
    }

    /// <summary>
    /// pro obnivneni podezreleho
    /// </summary>
    public void Obvinit()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗\n" +
                          "║Kterého podezřelého chceš obvinit? (1–5)              ║\n" +
                          "╚══════════════════════════════════════════════════════╝");
        try
        {
            vstupCisla = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("neni to cislo");
        }
        
        switch (vstupCisla)
        {
            case 1:
                if (_vrahIndex == 0)
                {
                    Console.WriteLine("vyhral si, vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                else
                {
                    Console.WriteLine("nebyl vrahem, prohral si. vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                break;
            case 2:
                if (_vrahIndex == 1)
                {
                    Console.WriteLine("vyhral si, vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                else
                {
                    Console.WriteLine("nebyl vrahem, prohral si. vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                break;
            case 3:
                if (_vrahIndex == 2)
                {
                    Console.WriteLine("vyhral si, vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                else
                {
                    Console.WriteLine("nebyl vrahem, prohral si. vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                break;
            case 4:
                if (_vrahIndex == 3)
                {
                    Console.WriteLine("vyhral si, vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                else
                {
                    Console.WriteLine("nebyl vrahem, prohral si. vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                break;
            case 5:
                if (_vrahIndex == 4)
                {
                    Console.WriteLine("vyhral si, vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                else
                {
                    Console.WriteLine("nebyl vrahem, prohral si. vrahem byl " + _podezrely[_vrahIndex].Jmeno);
                    vstup = "k";
                }
                break;
            default:
                Console.WriteLine("spatny vyber");
                break;
        }
    }

    public void OsobniVeci()
    {
        Console.WriteLine("ci veci chces videt (1-5)");
        try
        {
            vstupCisla = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("neni to cislo");
        }
        
        if (vstupCisla == 1)
        {
            StreamReader osobniVeciindex = new StreamReader("osobniveciindex0.txt");
            String text = "";
            while ((text = osobniVeciindex.ReadLine()) != null) 
            {
                Console.WriteLine(text);
            }
        }
        else if (vstupCisla == 2)
        {
            StreamReader osobniVeciindex = new StreamReader("osobniveciindex1.txt");
            String text = "";
            while ((text = osobniVeciindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (vstupCisla == 3)
        {
            StreamReader osobniVeciindex = new StreamReader("osobniveciindex2.txt");
            String text = "";
            while ((text = osobniVeciindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (vstupCisla == 4)
        {
            StreamReader osobniVeciindex = new StreamReader("osobniveciindex3.txt");
            String text = "";
            while ((text = osobniVeciindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (vstupCisla == 5)
        {
            StreamReader osobniVeciindex = new StreamReader("osobniveciindex4.txt");
            String text = "";
            while ((text = osobniVeciindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
    }
    

    private int vstupCisla;
    private int tempCislo;
    
    /// <summary>
    /// vyslechnout podezreleho
    /// </summary>
    public void Vyslechnout()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗\n" +
                          "║Kterého podezřelého chceš vyslýchat? (1–5)            ║\n" +
                          "╚══════════════════════════════════════════════════════╝");
        try
        {
            vstupCisla = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("neni to cislo");
        }
        
        tempCislo = vstupCisla;
        switch (vstupCisla)
        {
            case 1:
                Console.WriteLine(
                    _podezrely[0].Jmeno + " - " + _podezrely[0].Vek + " Let, " + _podezrely[0].OsobniUdaje);
                Console.WriteLine("Co chceš zjistit?\n" +
                                  "[1] Alibi\n" +
                                  "[2] Vztah k oběti\n" +
                                  "[3] Osobní údaje\n");
                try
                {
                    vstupCisla = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("neni to cislo");
                }
                switch (vstupCisla)
                {
                    case 1:
                        Alibi();
                        break;
                    case 2:
                        Vztah();
                        break;
                    case 3:
                        DalsiOsobniUdaje();
                        break;
                    default:
                        Console.WriteLine("spatny vyber");
                        break;
                }
                break;
            
            case 2:
                Console.WriteLine(
                    _podezrely[1].Jmeno + " - " + _podezrely[1].Vek + " Let, " + _podezrely[1].OsobniUdaje);
                Console.WriteLine("Co chceš zjistit?\n" +
                                  "[1] Alibi\n" +
                                  "[2] Vztah k oběti\n" +
                                  "[3] Osobní údaje\n");
                int vstupCisla2 = Convert.ToInt32(Console.ReadLine());
                switch (vstupCisla2)
                {
                    case 1:
                        Alibi();
                        break;
                    case 2:
                        Vztah();
                        break;
                    case 3:
                        DalsiOsobniUdaje();
                        break;
                    default:
                        Console.WriteLine("spatny vyber");
                        break;
                }
                break;
            case 3:
                Console.WriteLine(
                    _podezrely[2].Jmeno + " - " + _podezrely[2].Vek + " Let, " + _podezrely[2].OsobniUdaje);
                Console.WriteLine("Co chceš zjistit?\n" +
                                  "[1] Alibi\n" +
                                  "[2] Vztah k oběti\n" +
                                  "[3] Osobní údaje\n");
                int vstupCisla3 = Convert.ToInt32(Console.ReadLine());
                switch (vstupCisla3)
                {
                    case 1:
                        Alibi();
                        break;
                    case 2:
                        Vztah();
                        break;
                    case 3:
                        DalsiOsobniUdaje();
                        break;
                    default:
                        Console.WriteLine("spatny vyber");
                        break;
                }
                break;
            case 4:
                Console.WriteLine(
                    _podezrely[3].Jmeno + " - " + _podezrely[3].Vek + " Let, " + _podezrely[3].OsobniUdaje);
                Console.WriteLine("Co chceš zjistit?\n" +
                                  "[1] Alibi\n" +
                                  "[2] Vztah k oběti\n" +
                                  "[3] Osobní údaje\n");
                int vstupCisla4 = Convert.ToInt32(Console.ReadLine());
                switch (vstupCisla4)
                {
                    case 1:
                        Alibi();
                        break;
                    case 2:
                        Vztah();
                        break;
                    case 3:
                        DalsiOsobniUdaje();
                        break;
                    default:
                        Console.WriteLine("spatny vyber");
                        break;
                }
                break;
            case 5:
                Console.WriteLine(
                    _podezrely[4].Jmeno + " - " + _podezrely[4].Vek + " Let, " + _podezrely[4].OsobniUdaje);
                Console.WriteLine("Co chceš zjistit?\n" +
                                  "[1] Alibi\n" +
                                  "[2] Vztah k oběti\n" +
                                  "[3] Osobní údaje\n");
                int vstupCisla5 = Convert.ToInt32(Console.ReadLine());
                switch (vstupCisla5)
                {
                    case 1:
                        Alibi();
                        break;
                    case 2:
                        Vztah();
                        break;
                    case 3:
                        DalsiOsobniUdaje();
                        break;
                    default:
                        Console.WriteLine("spatny vyber");
                        break;
                }
                break;
            default:
                Console.WriteLine("spatny vyber");
                break;
        }
    }

    /// <summary>
    /// vypis alibi
    /// </summary>
    // public void Alibi()
    // {
    //     Console.WriteLine(_podezrely[vstupCisla - 1].Alibi);
    // }

    public void Alibi()
    {
        if (tempCislo == 1)
        {
            StreamReader alibiindex = new StreamReader("alibiindex0.txt");
            String text = "";
            while ((text = alibiindex.ReadLine()) != null) 
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 2)
        {
            StreamReader alibiindex = new StreamReader("alibiindex1.txt");
            String text = "";
            while ((text = alibiindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 3)
        {
            StreamReader alibiindex = new StreamReader("alibiindex2.txt");
            String text = "";
            while ((text = alibiindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 4)
        {
            StreamReader alibiindex = new StreamReader("alibiindex3.txt");
            String text = "";
            while ((text = alibiindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 5)
        {
            StreamReader alibiindex = new StreamReader("alibiindex4.txt");
            String text = "";
            while ((text = alibiindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
    }

    
    
    

    /// <summary>
    /// vytvareni podezrelych
    /// </summary>
    public void VytvareniPodezrelych()
    {
        _podezrely = new List<Postavy>();
        _podezrely.Add(new Postavy("Jeffrey Epstein", 66, "„spravoval jsem budovu\"", "správce budovy", "partner"));
        _podezrely.Add(new Postavy("Mr Beast", 67, "„pomahal jsem kuratora\"", "asistent kurátora", "kamarad"));
        _podezrely.Add(new Postavy("Adolf Kitler", 30, "„byl jsem s Epsteinem\"", "sponzor výstavy", "bratr"));
        _podezrely.Add(new Postavy("Osama Bin Laden", 67, "„varil jsem jidlo\"", "restaurátor", "spolubydlici"));
        _podezrely.Add(new Postavy("Vladimir Putin", 50, "„spravoval jsem budovu\"", "bezpečnostní technik", "soused"));
    }
    /*
     *velikost bot 30cm
     *travy vlasy
     *ma knira
     *velikost bot 35cm
     *rad pije vodku
     */
    
    public void DalsiOsobniUdaje()
    {
        if (tempCislo == 1)
        {
            StreamReader osobniUdajeindex = new StreamReader("osobniUdajeindex0.txt");
            String text = "";
            while ((text = osobniUdajeindex.ReadLine()) != null) 
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 2)
        {
            StreamReader osobniUdajeindex = new StreamReader("osobniUdajeindex1.txt");
            String text = "";
            while ((text = osobniUdajeindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 3)
        {
            StreamReader osobniUdajeindex = new StreamReader("osobniUdajeindex2.txt");
            String text = "";
            while ((text = osobniUdajeindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 4)
        {
            StreamReader osobniUdajeindex = new StreamReader("osobniUdajeindex3.txt");
            String text = "";
            while ((text = osobniUdajeindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
        else if (tempCislo == 5)
        {
            StreamReader osobniUdajeindex = new StreamReader("osobniUdajeindex4.txt");
            String text = "";
            while ((text = osobniUdajeindex.ReadLine()) != null)
            {
                Console.WriteLine(text);
            }
        }
    }
    
    public void Stopy()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗\n" +
                          "║STOPY Z MÍSTA ČINU                                    ║\n" +
                          "╚══════════════════════════════════════════════════════╝");
        if (_vrahIndex == 0)
        {
            StreamReader stopyindex = new StreamReader("stopyindex0.txt");
            String text = "";
            while((text = stopyindex.ReadLine()) != null){
                Console.WriteLine(text);
            }
        }
        else if (_vrahIndex == 1)
        {
            StreamReader stopyindex = new StreamReader("stopyindex1.txt");
            String text = "";
            while((text = stopyindex.ReadLine()) != null){
                Console.WriteLine(text);
            }
        }
        else if (_vrahIndex == 2)
        {
            StreamReader stopyindex = new StreamReader("stopyindex2.txt");
            String text = "";
            while((text = stopyindex.ReadLine()) != null){
                Console.WriteLine(text);
            }
        }
        else if (_vrahIndex == 3)
        {
            StreamReader stopyindex = new StreamReader("stopyindex3.txt");
            String text = "";
            while((text = stopyindex.ReadLine()) != null){
                Console.WriteLine(text);
            }
        }
        else if (_vrahIndex == 4)
        {
            StreamReader stopyindex = new StreamReader("stopyindex4.txt");
            String text = "";
            while((text = stopyindex.ReadLine()) != null){
                Console.WriteLine(text);
            }
        }
    }

    /// <summary>
    /// vypisuje informace o podezrelych 
    /// </summary>
    public void VypisPodezrelych()
    {
        for (int i = 0; i < _podezrely.Count; i++)
        {
            Console.WriteLine("[" + (i + 1) + "] " + _podezrely[i].Jmeno + " - " + _podezrely[i].Vek + " Let, " + _podezrely[i].OsobniUdaje);
        }
    }

    /// <summary>
    /// vypis vztahu
    /// </summary>
    public void Vztah()
    {
        Console.WriteLine(_podezrely[vstupCisla - 1].Vztah);
    }

    // public void Stopy()
    // {
    //     
    // }

    /// <summary>
    /// vypisuje vsechno
    /// </summary>
    public void VypisCely()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗\n" +
                          "║ DETEKTIV │ Případ č. 1 : Noc v muzeu                 ║ \n" +
                          "╚══════════════════════════════════════════════════════╝ \n" +
                          "Místo činu: Národní muzeum, Praha \n" +
                          "Čas smrti: 22:15 – 23:00\n" +
                          "Oběť: Dr. Karel Novák, kurátor sbírky");
        Console.WriteLine("╔══════════════════════════════════════════════════════╗\n" +
                          "║ PODEZŘELÍ                                            ║\n" +
                          "╚══════════════════════════════════════════════════════╝");
        VypisPodezrelych();
        Console.WriteLine();
        Console.WriteLine("Co chceš udělat? \n" +
                          "[V] Vyslechnout podezřelého \n" +
                          "[P] Prohlédnout osobní věci podezřelého \n" +
                          "[S] Zobrazit stopy z místa činu \n" +
                          "[O] Obvinit pachatele");
    }
    
    /// <summary>
    /// vypis vraha, jen pro kontrolu
    /// </summary>
    public void VypisVraha()
    {
        Console.WriteLine(_podezrely[_vrahIndex].Jmeno);
    }

}