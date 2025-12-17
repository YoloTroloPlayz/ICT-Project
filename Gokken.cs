using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpProject
{
    public static class Gokken
    {
        public static string WeergaveGetal = "000";
        public static bool GeneratieGestopt = true;
        public static bool Gewonnen = false;
        private static Random random = new Random();

        private static string last1 = "0";
        private static string last2 = "0";
        private static string last3 = "0";

        public static async Task Start_Generatie()
        {
            GeneratieGestopt = false;
            Gewonnen = false;

            for (int i = 0; i <= 800; i++)
            {
                string getallen;

                if (i < 200)
                    getallen = Genereer_Randoms(true, true, true);
                else if (i < 400)
                    getallen = Genereer_Randoms(true, true, false);
                else if (i < 600)
                    getallen = Genereer_Randoms(true, false, false);
                else
                    getallen = Genereer_Randoms(false, false, false);

                Toon_Randoms(getallen);
                await Task.Delay(70);
            }

            Stop_Generatie();
        }

        private static void Stop_Generatie()
        {
            GeneratieGestopt = true;
            if (last1 == last2 && last2 == last3 && last1 == last3)
            {
                Gewonnen = true;
            }
        }

        private static void Toon_Randoms(string getallen)
        {
            WeergaveGetal = getallen;
        }

        private static string Genereer_Randoms(bool stop1, bool stop2, bool stop3)
        {
            if (stop1) last1 = random.Next(0, 10).ToString();
            if (stop2) last2 = random.Next(0, 10).ToString();
            if (stop3) last3 = random.Next(0, 10).ToString();

            return last1 + last2 + last3;
        }
    }


}
