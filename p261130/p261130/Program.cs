namespace p261130;

class Program
{
    const int MaxM = 1000;

    static void Main(string[] args)
    {
        int n;
        int m;
        int[] orok = new int[MaxM];

        beolvasEsMegold1(out m, out n, ref orok);
        kiir(m, orok);
        megold3(m, ref orok);
        megold4(m, ref orok);
    }

    static void beolvasEsMegold1(out int m, out int n, ref int[] orok)
    {
        Console.Error.WriteLine("M N=?");
        string[] tmp = Console.ReadLine().Split(' ');
        m = int.Parse(tmp[0]);
        n = int.Parse(tmp[1]);
        int leghosszabb = 0;

        for (int i = 0; i < n; i++)
        {
            tmp = Console.ReadLine().Split(' ');
            int k = int.Parse(tmp[0]);
            int v = int.Parse(tmp[1]);
            if (leghosszabb < v - k + 1)
            {
                leghosszabb = v - k + 1;
            }

            for (int j = k - 1; j < v; j++)
            {
                orok[j]++;
            }
        }

        Console.WriteLine(leghosszabb);
    }

    static void kiir(int m, int[] orok)
    {
        Console.Write(orok[0]);
        for (int j = 1; j < m; j++)
        {
            Console.Write(" " + orok[j]);
        }
        Console.WriteLine();
    }

    static void megold3(int m, ref int[] orok)
    {
        int legtobben = 0;
        for (int j = 1; j < m; j++)
        {
            if (orok[j] > orok[legtobben])
            {
                legtobben = j;
            }
        }

        Console.WriteLine(legtobben + 1);
    }

    static void megold4(int m, ref int[] orok)
    {
        int mxsk = -1;
        int mxsh = 0;
        int sk = -1;
        int sh = 0;

        for (int j = 0; j < m; j++)
        {
            if (orok[j] < 2)
            {
                if (sk == -1)
                {
                    sk = j;
                    sh = 1;
                }
                else
                {
                    sh++;
                }
            }
            else
            {
                if (sk != -1)
                {
                    if (sh > mxsh)
                    {
                        mxsh = sh;
                        mxsk = sk + 1;
                    }
                    sk = -1;
                    sh = 0;
                }
            }
        }
        
        if (sk != -1 && sh > mxsh)
        {
            mxsh = sh;
            mxsk = sk + 1;
        }

        if (mxsh == 0)
        {
            Console.WriteLine("0");
        }
        else
        {
            Console.WriteLine(mxsk + " " + (mxsk + mxsh - 1));
        }
    }
}