namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy számot: ");
            int szam = Convert.ToInt32(Console.ReadLine());

            List<int> osztok = new List<int>();
            for (int i = 2; i < szam / 2 + 1; i++)
            {
                if (szam % i == 0) osztok.Add(i);
            }
            if (osztok.Count == 0)
                Console.WriteLine("ez egy prímszám");
            else
                foreach (int i in osztok) Console.WriteLine($"{i}");




            List<int> primosztok = new List<int>();
            int j = 0;
            while (szam != 1)
            {
                if (szam % osztok[j] == 0)
                {
                    szam = szam / osztok[j];
                    primosztok.Add(osztok[j]);
                }
                else j++;
            }


            string eredmeny = "";
            int seged = 1;
            for (int i = 1; i < primosztok.Count; i++)
            {
                if (primosztok[i] == primosztok[i - 1])
                {
                    seged++;
                    if (i + 1 == primosztok.Count) eredmeny += ($"{primosztok[i - 1]}^{seged}");
                }
                else
                {
                    eredmeny += ($"{primosztok[i - 1]}^{seged}*");
                    seged = 1;
                    if (i + 1 == primosztok.Count) eredmeny += ($"{primosztok[i]}^{seged}");
                }

            }
            Console.WriteLine(eredmeny);
        }
    }
}
