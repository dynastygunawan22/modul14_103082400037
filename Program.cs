using System;

namespace Modul14Refactor
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            PusatDataSingleton data1 = PusatDataSingleton.GetDataSingleton();
            PusatDataSingleton data2 = PusatDataSingleton.GetDataSingleton();

            data1.AddSebuahData("Dynasty Danna Gunawan");
            data1.AddSebuahData("Anggota Kelompok 1");
            data1.AddSebuahData("Anggota Kelompok 2");
            data1.AddSebuahData("Asisten Praktikum");

            Console.WriteLine("Data pada data2 sebelum penghapusan:");
            data2.PrintSemuaData();

            data2.HapusSebuahData(3);

            Console.WriteLine();
            Console.WriteLine("Data pada data1 setelah asisten dihapus:");
            data1.PrintSemuaData();

            Console.WriteLine();
            Console.WriteLine($"Jumlah data pada data1 = {data1.GetSemuaData().Count}");
            Console.WriteLine($"Jumlah data pada data2 = {data2.GetSemuaData().Count}");
        }
    }
}
