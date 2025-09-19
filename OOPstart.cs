using System;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;




namespace OOP_c_
{
    internal class OOPstart
    {

        public static void Main()
        {
            //////Inimene inimene1 = new Inimene();
            //Õpilane inimene1 = new Õpilane();
            //inimene1.Nimi = "Mati";
            //inimene1.Vanus = 30;

            //inimene1.Tervita();
            //Console.WriteLine("Vanus: " + inimene1.Vanus);

            //Õpilane inimene2 = new Õpilane();
            //inimene2.Tervita();
            //Console.WriteLine("Vanus: " + inimene2.Vanus);

            //Töötaja töötaja1 = new Töötaja();
            //töötaja1.Nimi = "Jaan";
            //töötaja1.Vanus = 40;
            //töötaja1.Ametikoht = "Insener";

            //töötaja1.Tervita();
            //töötaja1.Töötan();
            //töötaja1.Tunnid = 45;
            //double palk = töötaja1.ArvutaPalk();

            //Console.WriteLine($"algne konto on {töötaja1.Konto.Saldo} eurot");
            //töötaja1.Konto.Saldo += 1000;
            //Console.WriteLine($"welcome bonus 1xbet {töötaja1.Konto.Saldo} eurot");
            //töötaja1.Konto.VõtaRaha(200);

            //töötaja1.Konto.LisaRaha(palk);



            //Console.ReadLine();

            //Loom loom1 = new Koer { Nimi = "nastja" };
            //Loom loom2 = new Kass { Nimi = "bebe" };
            //Loom loom3 = new Siga { Nimi = "adri" };



            //loom1.TeeHääl();
            //loom1.Söö();
            //loom1.Liigu();
            //loom1.TeeMidagi();

            //Console.WriteLine();
            //loom2.TeeHääl();
            //loom2.Söö();
            //loom2.Liigu();
            //loom2.TeeMidagi();

            //Console.WriteLine();

            //loom3.TeeHääl();
            //loom3.Söö();
            //loom3.Liigu();
            //loom3.TeeMidagi();

            //Console.ReadLine();


            List<IKujund> kujundid = new List<IKujund>();

            while (true)
            {
                Console.WriteLine("\nVali kujund: 1=Ruut, 2=Ring, 3=Kolmnurk, 0=Välju");
                string valik = Console.ReadLine();

                if (valik == "0") break;

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta küljepikkus: ");
                        if (double.TryParse(Console.ReadLine(), out double külg) && külg > 0)
                        {
                            kujundid.Add(new Ruut(külg));
                        }
                        else
                        {
                            Console.WriteLine("Palun sisesta positiivne arv.");
                        }
                        break;

                    case "2":
                        Console.Write("Sisesta raadius: ");
                        if (double.TryParse(Console.ReadLine(), out double r) && r > 0)
                        {
                            kujundid.Add(new Ring(r));
                        }
                        else
                        {
                            Console.WriteLine("Palun sisesta positiivne arv.");
                        }
                        break;

                    case "3":
                        Console.Write("Sisesta kolm külge (A B C): ");
                        string[] osad = Console.ReadLine().Split();
                        if (osad.Length == 3 &&
                            double.TryParse(osad[0], out double a) && a > 0 &&
                            double.TryParse(osad[1], out double b) && b > 0 &&
                            double.TryParse(osad[2], out double c) && c > 0)
                        {
                            kujundid.Add(new Kolmnurk(a, b, c));
                        }
                        else
                        {
                            Console.WriteLine("Palun sisesta kolm positiivset arvu korrektselt.");
                        }
                        break;

                    default:
                        Console.WriteLine("Tundmatu valik.");
                        break;
                }
            }

            Console.WriteLine("\n--- Kujundite tulemused ---");
            foreach (var kujund in kujundid)
            {
                Console.WriteLine($"Pindala: {kujund.ArvutaPindala():F2}, Ümbermõõt: {kujund.ArvutaÜmbermõõt():F2}");
            }
        }
    }
}

