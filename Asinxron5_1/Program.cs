using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Asinxron5_1;
    class Program
    {
        static int totalFiles = 0;
        static int completedFiles = 0;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введите путь: ");
            string path = Console.ReadLine();

            if (!Directory.Exists(path))
            {
                Console.WriteLine("❌ Папка не найдена");
                return;
            }

            string[] files = Directory.GetFiles(path, "*.txt", SearchOption.AllDirectories);
            totalFiles = files.Length;

            Console.WriteLine($"Найдено: {totalFiles} файлов");

            Stopwatch sw = Stopwatch.StartNew();

            using (ManualResetEvent finishEvent = new ManualResetEvent(false))
            {
                int remaining = totalFiles;

                foreach (var file in files)
                {
                    
                    ThreadPool.QueueUserWorkItem(async _ =>
                    {
                        Console.WriteLine($"[THREAD {Thread.CurrentThread.ManagedThreadId}] Старт: {file}");

                        await ProcessFileAsync(file);

                        Interlocked.Increment(ref completedFiles);

                        if (Interlocked.Decrement(ref remaining) == 0)
                        {
                            finishEvent.Set();
                        }
                    });
                }

                finishEvent.WaitOne();
            }

            sw.Stop();

            Console.WriteLine("\n==============================");
            Console.WriteLine($"Файлов обработано: {completedFiles}/{totalFiles}");
            Console.WriteLine($"Время: {sw.Elapsed}");
        }

       
        static async Task ProcessFileAsync(string path)
        {
            try
            {
                string text = File.ReadAllText(path);

                string encrypted = Encrypt(text);

                string newPath = path + ".enc";

                await File.WriteAllTextAsync(newPath, encrypted);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        
        static string Encrypt(string input)
        {
            var sb = new StringBuilder(); // использую этот метод, для быстрого коннекта строк, в инете нашел

            int shift = DateTime.Now.Millisecond % 5 + 1; 

            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    sb.Append((char)((((c - offset) + shift) % 26) + offset));
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
    }