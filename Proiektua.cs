// ===============================================
//  Empresaren izena: Burger Express
//  Egilea: Ádrian Corroza
// ===============================================

using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    public class Proiektua
    {
        // Gordeko diren lista
        private List<Eskarera> listaEskaerak = new List<Eskarera>();

        // Eguneko menuaren aldagaia
        private string menuEguneko = "Burguer Express Special";

        // Programaren exekuzio nagusia
        public void run()
        {
            LehenMezua();
            MenuNagusia();
        }

        // Lehen mezua pantailan erakustea
        private void LehenMezua()
        {
            Console.Clear();
            Console.WriteLine("=========================================");
            Console.WriteLine("       Ongi etorri Burger Express        ");
            Console.WriteLine("=========================================");
            Console.WriteLine();
            Console.WriteLine("Sakatu ENTER jarraitzeko...");
            Console.ReadLine();
        }

        // Menu nagusia
        private void MenuNagusia()
        {
            int opcion = 0;
            int aukera;

            do
            {
                Console.Clear();
                Console.WriteLine("===== MENU NAGUSIA =====");
                Console.WriteLine("1. Sortu eskaera berria");
                Console.WriteLine("2. Ikusi aurreko eskaerak");
                Console.WriteLine("3. Bilatu eskaera izenaren arabera");
                Console.WriteLine("4. Ezabatu eskaera");
                Console.WriteLine("5. Erakutsi estatistikak");
                Console.WriteLine("6. Eguneko menuaren konfigurazioa");
                Console.WriteLine("7. Irten");
                Console.WriteLine("==========================");
                Console.Write("Aukeratu aukera bat (1-7): ");

                if (int.TryParse(Console.ReadLine(), out aukera))
                {
                    opcion = aukera;
                    switch (aukera)
                    {
                        case 1: SortuEskaeraBerria(); break;
                        case 2: IkusiAurrekoEskaerak(); break;
                        case 3: BilatuEskaeraIzenarenArabera(); break;
                        case 4: EzabatuEskaera(); break;
                        case 5: ErakutsiEstatistikak(); break;
                        case 6: EgunekoMenuarenKonfigurazioa(); break;
                        case 7: Irten(); break;
                        default:
                            Console.WriteLine("Aukera ez da baliozkoa. Saiatu berriro.");
                            Pausa();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Sartu zenbaki bat 1 eta 7 artean.");
                    Pausa();
                }

            } while (opcion != 7);
        }

        // =======================================
        // ESKARI BERRIA SORTU
        // =======================================
        private void SortuEskaeraBerria()
        {
            Console.Clear();
            Console.WriteLine("=== ESKARI BERRIA SORTU ===");

            // Bezeroaren izena eskatzea
            string izena = EskareraTestua("Sartu bezeroaren izena: ");

            // Hamburguesaren tamaina aukeratzea
            string tamaina = EskareraTamaina();

            // Haragi motaren aukeraketa
            string haragiaMota = EskareraHaragiaMota();

            // Osagaien aukeraketa
            List<string> osagaiak = EskareraOsagaiak();

            // Edari eta osagarriaren aukeraketa
            string edaria = EskareraTestua("Sartu edaria (adibidez: Coca-Cola, Fanta, Ura): ");
            string osagarria = EskareraTestua("Sartu osagarria (adibidez: patatak, tipulak, osagarririk gabe): ");

            // Eskariaren datuak gordetzea
            Eskarera eskaeraBerria = new Eskarera
            {
                BezeroarenIzena = izena,
                Tamaina = tamaina,
                HaragiaMota = haragiaMota,
                Osagaiak = osagaiak,
                Edaria = edaria,
                Osagarria = osagarria,
                DataOrdua = DateTime.Now
            };

            listaEskaerak.Add(eskaeraBerria);

            // Eskariaren laburpena pantailan erakustea
            ErakutsiEskaeraLaburpena(eskaeraBerria);
            Pausa();
        }

        // ==================================================
        // ESKARIAK TESTUAK EGIN
        // ==================================================
        private string EskareraTestua(string mezua)
        {
            string testua;
            do
            {
                Console.Write(mezua);
                testua = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(testua))
                    Console.WriteLine("Ezin duzu hutsik utzi!, Saiatu berriro.");
            } while (string.IsNullOrWhiteSpace(testua));

            return testua;
        }

        // ==================================================
        // HAMBURGUESAREN TAMAINA AUKERATU
        // ==================================================
        private string EskareraTamaina()
        {
            Console.WriteLine("Aukeratu hamburguesaren tamaina:");
            Console.WriteLine("1. Txikia (S)");
            Console.WriteLine("2. Ertaina (M)");
            Console.WriteLine("3. Handia (L)");
            int aukera;
            do { Console.Write("Aukera (1-3): "); }
            while (!int.TryParse(Console.ReadLine(), out aukera) || aukera < 1 || aukera > 3);

            return aukera switch
            {
                1 => "Txikia",
                2 => "Ertaina",
                3 => "Handia",
                _ => "Ertaina",
            };
        }

        // ==================================================
        // HARRAGI MOTA AUKERATU
        // ==================================================
        private string EskareraHaragiaMota()
        {
            Console.WriteLine("Aukeratu haragi mota:");
            Console.WriteLine("1. Behi haragia");
            Console.WriteLine("2. Oiloa");
            Console.WriteLine("3. Barazkiak");
            int aukera;
            do { Console.Write("Aukera (1-3): "); }
            while (!int.TryParse(Console.ReadLine(), out aukera) || aukera < 1 || aukera > 3);

            return aukera switch
            {
                1 => "Behi haragia",
                2 => "Oiloa",
                3 => "Barazkiak",
                _ => "Behi haragia",
            };
        }

        // ==================================================
        // OSAGAIAK AUKERATU
        // ==================================================
        private List<string> EskareraOsagaiak()
        {
            List<string> osagaiak = new List<string>();
            Console.WriteLine("Aukeratu osagai osagarriak:");
            string[] aukerak = { "Gazta", "Bacon", "Letxuga", "Tomate", "Tipula" };

            for (int i = 0; i < aukerak.Length; i++)
            {
                Console.Write($"Osagai {aukerak[i]} nahi duzu? (b/e): ");
                string erantzuna = Console.ReadLine()!;
                if (erantzuna.ToLower() == "b")
                    osagaiak.Add(aukerak[i]);
            }

            return osagaiak;
        }

        // ==================================================
        // ESKARIAREN LABURPENA ERAKUTSI
        // ==================================================
        private void ErakutsiEskaeraLaburpena(Eskarera p)
        {
            Console.WriteLine("\n=== ESKAERAREN LABURPENA ===");
            Console.WriteLine($"Bezeroa: {p.BezeroarenIzena}");
            Console.WriteLine($"Tamaina: {p.Tamaina}");
            Console.WriteLine($"Haragi mota: {p.HaragiaMota}");
            Console.WriteLine("Osagai osagarriak: " + (p.Osagaiak.Count > 0 ? string.Join(", ", p.Osagaiak) : "Ezer ez"));
            Console.WriteLine($"Edaria: {p.Edaria}");
            Console.WriteLine($"Osagarria: {p.Osagarria}");
            Console.WriteLine($"Data eta ordua: {p.DataOrdua}");
            Console.WriteLine("==========================");
        }

        // ==================================================
        // AURREKO ESKAERAK IKUSI
        // ==================================================
        private void IkusiAurrekoEskaerak()
        {
            Console.Clear();
            Console.WriteLine("=== IKUSI AURREKO ESKAERAK ===");
            if (listaEskaerak.Count == 0)
            {
                Console.WriteLine("Ez dago aurreko eskaerarik.");
            }
            else
            {
                for (int i = 0; i < listaEskaerak.Count; i++)
                {
                    Console.WriteLine($"\n--- ESKAERA {i + 1} ---");
                    ErakutsiEskaeraLaburpena(listaEskaerak[i]);
                }
            }
            Pausa();
        }

        // ==================================================
        // ESKAERA BILATU IZENAREN ARABERA
        // ==================================================
        private void BilatuEskaeraIzenarenArabera()
        {
            Console.Clear();
            Console.WriteLine("=== BILATU ESKAERA IZENAREN ARABERA ===");
            string izena = EskareraTestua("Sartu bezeroaren izena bilatzeko: ");
            int kontagailua = 0;

            for (int i = 0; i < listaEskaerak.Count; i++)
            {
                if (listaEskaerak[i].BezeroarenIzena.ToLower() == izena.ToLower())
                {
                    Console.WriteLine($"\n--- ESKAERA #{kontagailua + 1} ---");
                    ErakutsiEskaeraLaburpena(listaEskaerak[i]);
                    kontagailua++;
                }
            }

            if (kontagailua == 0)
                Console.WriteLine("Ez da aurkitu eskaerarik emandako izenarekin.");

            Pausa();
        }

        // ==================================================
        // ESKAERA EZABATU
        // ==================================================
        private void EzabatuEskaera()
        {
            Console.Clear();
            Console.WriteLine("=== EZABATU ESKAERA ===");
            string izena = EskareraTestua("Sartu ezabatu nahi duzun bezeroaren izena: ");
            List<int> aurkitutakoIndizeak = new List<int>();

            for (int i = 0; i < listaEskaerak.Count; i++)
            {
                if (listaEskaerak[i].BezeroarenIzena.ToLower() == izena.ToLower())
                    aurkitutakoIndizeak.Add(i);
            }

            if (aurkitutakoIndizeak.Count == 0)
            {
                Console.WriteLine("Ez da aurkitu eskaerarik emandako izenarekin.");
                Pausa();
                return;
            }

            Console.WriteLine("Aurkitu diren eskaerak:");
            for (int j = 0; j < aurkitutakoIndizeak.Count; j++)
            {
                Console.WriteLine($"\n--- ESKAERA #{j + 1} ---");
                ErakutsiEskaeraLaburpena(listaEskaerak[aurkitutakoIndizeak[j]]);
            }

            int aukera;
            do
            {
                Console.Write($"Sartu ezabatu nahi duzun eskaeraren zenbakia (1-{aurkitutakoIndizeak.Count}): ");
            } while (!int.TryParse(Console.ReadLine(), out aukera) || aukera < 1 || aukera > aurkitutakoIndizeak.Count);

            int indizeaEzabatu = aurkitutakoIndizeak[aukera - 1];
            listaEskaerak.RemoveAt(indizeaEzabatu);
            Console.WriteLine("Eskaera arrakastaz ezabatu da.");
            Pausa();
        }

        // ==================================================
        // ESTATISTIKAK ERAKUTSI
        // ==================================================
        private void ErakutsiEstatistikak()
        {
            Console.Clear();
            Console.WriteLine("=== ESTATISTIKAK ===");
            int totalEskaerak = listaEskaerak.Count;
            Console.WriteLine($"Guztira eskaerak: {totalEskaerak}");

            if (totalEskaerak == 0)
            {
                Console.WriteLine("Ez dago estatistikarik oraindik");
                Pausa();
                return;
            }

            int txikia = 0, ertaina = 0, handia = 0;
            int behi = 0, oiloa = 0, barazkiak = 0;
            Dictionary<string, int> osagaiKopurua = new Dictionary<string, int>();

            foreach (var eskaera in listaEskaerak)
            {
                switch (eskaera.Tamaina)
                {
                    case "Txikia": txikia++; break;
                    case "Ertaina": ertaina++; break;
                    case "Handia": handia++; break;
                }

                switch (eskaera.HaragiaMota)
                {
                    case "Behi haragia": behi++; break;
                    case "Oiloa": oiloa++; break;
                    case "Barazkiak": barazkiak++; break;
                }

                foreach (var osagaia in eskaera.Osagaiak)
                {
                    if (osagaiKopurua.ContainsKey(osagaia))
                        osagaiKopurua[osagaia]++;
                    else
                        osagaiKopurua[osagaia] = 1;
                }
            }

            Console.WriteLine("\n=== Tamainen arabera ===");
            Console.WriteLine($"Txikia: {txikia}");
            Console.WriteLine($"Ertaina: {ertaina}");
            Console.WriteLine($"Handia: {handia}");

            Console.WriteLine("\n=== Haragi motaren arabera ===");
            Console.WriteLine($"Behi haragia: {behi}");
            Console.WriteLine($"Oiloa: {oiloa}");
            Console.WriteLine($"Barazkiak: {barazkiak}");

            Console.WriteLine("\n=== Osagai osagarrien arabera ===");
            foreach (var osagaia in osagaiKopurua)
                Console.WriteLine($"{osagaia.Key}: {osagaia.Value}");

            Pausa();
        }

        // ==================================================
        // EGUNEKO MENUAREN KONFIGURAZIOA
        // ==================================================
        private void EgunekoMenuarenKonfigurazioa()
        {
            Console.Clear();
            Console.WriteLine("=== EGUNEKO MENUAREN KONFIGURAZIOA ===");
            Console.WriteLine($"Eguneko menu aktuala: {menuEguneko}");
            Console.Write("Sartu egunerako menu berria: ");
            menuEguneko = Console.ReadLine()!;
            Console.WriteLine($"Eguneko menu berria ezarri da: {menuEguneko}");
            Pausa();
        }

        // ==================================================
        // IRTEERA
        // ==================================================
        private void Irten()
        {
            Console.Clear();
            Console.WriteLine("Eskerrik asko Burger Express aukeratzeagatik!");
            Console.WriteLine("Gero arte!");
            Pausa();
        }

        // ==================================================
        // PAUSA
        // ==================================================
        private void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Sakatu ENTER jarraitzeko...");
            Console.ReadLine();
        }
    }

    // ==================================================
    // ESKARIAREN EREDUA
    // ==================================================
    public struct Eskarera
    {
        public string BezeroarenIzena;
        public string Tamaina;
        public string HaragiaMota;
        public List<string> Osagaiak;
        public string Edaria;
        public string Osagarria;
        public DateTime DataOrdua;
    }
}
