// Matwi Ziad - C6OJIF - ziadgabesz@gmail.com


using System;
using System.Diagnostics;

namespace FagyosNapok
{
    class Program
    {

        static int FagyosOsszegzes(int[] meresek, int n)
        {
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (meresek[i] < 0)
                {
                    db++;
                }
            }
            return db;


        }
        
        static void Main(string[] args)
        {
            //Be : n eleme N (ilyenkor unsigned int kell?), meresek eleme Z 
            int n;
            int[] meresek;
            //Ki: db
            int db;
            //Beolvasás:
            //Mivel alapvetően a Bíróban kerül ellenőrzésre a kód,
            //  és ott mindig helyes bemenettel fut, 
            // így előfeltétel vizsgálat nem szükséges. 
            // Elemi felhasználóbarátság elvárható (Console.Error.Write).
            n = int.Parse(Console.ReadLine());
            meresek = new int[n];
            for (int i = 0; i < n; i++)
            {
                meresek[i] = int.Parse(Console.ReadLine());
            }
            db = FagyosOsszegzes(meresek, n);
            Console.WriteLine(db);




        }
        

    }
}