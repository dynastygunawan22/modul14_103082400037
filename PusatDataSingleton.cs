using System;
using System.Collections.Generic;

namespace Modul14Refactor
{
    /// <summary>
    /// Menyimpan data dengan konsep Singleton agar seluruh program
    /// memakai satu objek yang sama.
    /// </summary>
    public sealed class PusatDataSingleton
    {
        private static PusatDataSingleton? _instance;
        private readonly List<string> _dataTersimpan;

        private PusatDataSingleton()
        {
            _dataTersimpan = new List<string>();
        }

        public static PusatDataSingleton GetDataSingleton()
        {
            _instance ??= new PusatDataSingleton();
            return _instance;
        }

        public List<string> GetSemuaData()
        {
            return _dataTersimpan;
        }

        public void PrintSemuaData()
        {
            for (int i = 0; i < _dataTersimpan.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_dataTersimpan[i]}");
            }
        }

        public void AddSebuahData(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            _dataTersimpan.Add(input.Trim());
        }

        public void HapusSebuahData(int index)
        {
            if (index < 0 || index >= _dataTersimpan.Count)
            {
                Console.WriteLine("Index tidak valid, data tidak dapat dihapus.");
                return;
            }

            _dataTersimpan.RemoveAt(index);
        }
    }
}
