// Bükki Gergely
// C706RO
// c706ro@inf.elte.hu
// https://progalap.elte.hu/specifikacio/v1/?uuid=adc1db8e-c03a-4b1d-a4ce-6dfea8a9a59c
// https://progalap.elte.hu/stuki/v1/?uuid=feca8ddf-3543-4c6d-950e-62d9ba5ae938

namespace Beadando2_BG;

class Program
{

    struct Vilagcsucs
    {
        public int t;
        public int m; 
    }

    const int MaxN = 100;
    
    static void Main(string[] args)
    {
        // deklaracio
        int n;
        Vilagcsucs[] v = new Vilagcsucs[MaxN];
        int maxCsucs;

        // beolvasas
        beolvas(out n, ref v);

        //feldolgozas
        maxCsucs = evDb(v[1].t, n, v);
        for (int i = 1; i < n; i++)
        {
            if (evDb(v[i].t, n, v) > maxCsucs)
            {
                maxCsucs = evDb(v[i].t, n, v);
            }
        }

        //kiiras
        Console.Error.WriteLine("Az egy evben elert legtob, az elozonel magasabb vilagcsucsok szama");
        Console.WriteLine(maxCsucs);
    }

    static void beolvas(out int n, ref Vilagcsucs[] v)
    {
        Console.Error.Write("N: ");
        n = Int32.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.Error.WriteLine("A(z) " + (i+1) +". vilagcsucs: ");
            string[] tmp = Console.ReadLine().Split(" ");
            v[i].t = Int32.Parse(tmp[0]);
            v[i].m = Int32.Parse(tmp[1]);
        }
    }

    static int evDb(int ev, int n ,Vilagcsucs[] v)
    {
        int db = 0;
        for (int i = 0; i < n; i++)
        {
            if (v[i].t == ev && !voltMar(i, v))
            {
                db++;
            }
        }

        return db;
    }

    static bool voltMar(int k, Vilagcsucs[] v)
    {
        int j = 0;
        while (j <= (k - 1) && v[j].m != v[k].m)
        {
            j++;
        }

        return j <= (k - 1);
    }
}