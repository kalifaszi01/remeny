using System;
using System.Collections.Generic;
using System.IO;
using MySql.Data.MySqlClient;

namespace tanulok
{
    class Adatbazis
    {
        
        public static void Kapcsolodas()
        {
            string connectionString =
            "Server=localhost;" +
            "Database=tanulok_db;" +
            "Uid=root;" +
            "Pwd=;" +
            "Port=3307;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                Console.WriteLine("Sikeres kapcsolódás az adatbázishoz.");
                MySqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM tanulok";
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["tanulo_neve"]}, {reader["osztalya"]}, {reader["eletkora"]}, {reader["feleves_atlag"]}, {reader["ev_vegi_atlag"]}");
                }

            }

        }
    }
    class Tanulo
    {
        public string Nev { get; set; }
        public int Kor { get; set; }
        public string Osztaly { get; set; }
        public double Felev_atlag { get; set; }
        public double Evveg_atlag { get; set; }


        public Tanulo(string nev, int kor, string osztaly, double felev_atlag, double evveg_atlag)
        {
            Nev = nev;
            Kor = kor;
            Osztaly = osztaly;
            Felev_atlag = felev_atlag;
            Evveg_atlag = evveg_atlag;
        }
        public override string ToString()
        {
            return $"{Nev} | {Kor} | {Osztaly} | {Felev_atlag} | {Evveg_atlag}";

        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("\r\n─────────────────────╔╗╔╗\r\n─────────────────────║║║║\r\n╔══╦══╦╗╔╗╔╦══╦═╦══╦═╝║║╚═╦╗─╔╦╗\r\n║╔╗║╔╗║╚╝╚╝║║═╣╔╣║═╣╔╗║║╔╗║║─║╠╝\r\n║╚╝║╚╝╠╗╔╗╔╣║═╣║║║═╣╚╝║║╚╝║╚═╝╠╗\r\n║╔═╩══╝╚╝╚╝╚══╩╝╚══╩══╝╚══╩═╗╔╩╝\r\n║║────────────────────────╔═╝║\r\n╚╝────────────────────────╚══╝");
            Console.WriteLine("\r\n██████╗░░█████╗░██╗░░░░░██╗███╗░░██╗████████╗  ░██████╗░█████╗░███████╗████████╗\r\n██╔══██╗██╔══██╗██║░░░░░██║████╗░██║╚══██╔══╝  ██╔════╝██╔══██╗██╔════╝╚══██╔══╝\r\n██████╦╝███████║██║░░░░░██║██╔██╗██║░░░██║░░░  ╚█████╗░██║░░██║█████╗░░░░░██║░░░\r\n██╔══██╗██╔══██║██║░░░░░██║██║╚████║░░░██║░░░  ░╚═══██╗██║░░██║██╔══╝░░░░░██║░░░\r\n██████╦╝██║░░██║███████╗██║██║░╚███║░░░██║░░░  ██████╔╝╚█████╔╝██║░░░░░░░░██║░░░\r\n╚═════╝░╚═╝░░╚═╝╚══════╝╚═╝╚═╝░░╚══╝░░░╚═╝░░░  ╚═════╝░░╚════╝░╚═╝░░░░░░░░╚═╝░░░");
            Console.WriteLine("\r\n\t█▀▀█ █▀▀▄ █▀▀▄ █▀▀█ 　 ▄█░ ▄▀▀▄ ░█▀█░ █▀▀█ ░ \r\n\t█▄▄█ █░░█ █░░█ █░░█ 　 ░█░ ▀▄▄█ █▄▄█▄ █▄▀█ ▄ \r\n\t▀░░▀ ▀░░▀ ▀░░▀ ▀▀▀▀ 　 ▄█▄ ░▄▄▀ ░░░█░ █▄▄█ █");
            string filepath = "tanulok.csv";
            Beolvasas(filepath);
            Adatbazis.Kapcsolodas();
        }
        private static void Beolvasas(string path)
        {
            List<Tanulo> tanulok = new List<Tanulo>();

            using (var sr = new StreamReader(path))
            {
                string header = sr.ReadLine();
                Console.WriteLine(header);
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    var values = line.Split(',');
                    string nev = values[0];

                    string osztaly = values[1];
                    int kor = int.Parse(values[2]);
                    //double felev_atlag = double.Parse(values[3]);
                    double evveg_atlag = double.Parse(values[3].Replace('.', ','));
                    double felev_atlag = double.Parse(values[4].Replace('.', ','));
                    Tanulo tanulo = new Tanulo(nev, kor, osztaly, felev_atlag, evveg_atlag);
                    tanulok.Add(tanulo);
                    

                }
                for (int i = 0; i < tanulok.Count; i++)
                {
                    Console.WriteLine($"{tanulok[i].ToString()} \n");
                }
         
            }
        }
 
    }


}
