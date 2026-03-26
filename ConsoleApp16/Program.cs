using System;
using System.Threading;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace SystemProgrammingPart2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Многопоточность и асинхронность. Часть 2 ===\n");
                Console.WriteLine("1 - Задание 1: Генерация чисел, букв, символов с приоритетами");
                Console.WriteLine("2 - Задание 2: Копирование файла с прогрессом");
                Console.WriteLine("3 - Задание 3: Копирование файла с паузой и остановкой");
                Console.WriteLine("4 - Задание 4: Копирование директории");
                Console.WriteLine("5 - Задание 5: Копирование директории с паузой и остановкой");
                Console.WriteLine("6 - Задание 6: Факториал числа (асинхронно)");
                Console.WriteLine("7 - Задание 7: Степень числа (асинхронно)");
                Console.WriteLine("8 - Задание 8: Анализ текста (гласные, согласные, символы)");
                Console.WriteLine("0 - Выход");
                Console.Write("\nВыбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1();
                        break;
                    case "2":
                        Task2();
                        break;
                    case "3":
                        Task3();
                        break;
                    case "4":
                        Task4();
                        break;
                    case "5":
                        Task5();
                        break;
                    case "6":
                        Task6();
                        break;
                    case "7":
                        Task7();
                        break;
                    case "8":
                        Task8();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void Task1()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 1: Генерация чисел, букв, символов ===\n");

            Console.Write("Количество итераций: ");
            int iterations = int.Parse(Console.ReadLine());

            Console.WriteLine("\nПриоритеты (Lowest, BelowNormal, Normal, AboveNormal, Highest):");
            Console.Write("Приоритет для потока чисел: ");
            ThreadPriority numPriority = (ThreadPriority)Enum.Parse(typeof(ThreadPriority), Console.ReadLine(), true);

            Console.Write("Приоритет для потока букв: ");
            ThreadPriority letterPriority = (ThreadPriority)Enum.Parse(typeof(ThreadPriority), Console.ReadLine(), true);

            Console.Write("Приоритет для потока символов: ");
            ThreadPriority symbolPriority = (ThreadPriority)Enum.Parse(typeof(ThreadPriority), Console.ReadLine(), true);

            bool running = true;
            object locker = new object();

            Thread numThread = new Thread(() => {
                Random rand = new Random();
                for (int i = 0; i < iterations && running; i++)
                {
                    lock (locker)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[Числа] {rand.Next(0, 100)}");
                        Console.ResetColor();
                    }
                    Thread.Sleep(50);
                }
            });
            numThread.Priority = numPriority;

            Thread letterThread = new Thread(() => {
                Random rand = new Random();
                char[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".ToCharArray();
                for (int i = 0; i < iterations && running; i++)
                {
                    lock (locker)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[Буквы] {letters[rand.Next(letters.Length)]}");
                        Console.ResetColor();
                    }
                    Thread.Sleep(50);
                }
            });
            letterThread.Priority = letterPriority;

            Thread symbolThread = new Thread(() => {
                Random rand = new Random();
                char[] symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?/~`".ToCharArray();
                for (int i = 0; i < iterations && running; i++)
                {
                    lock (locker)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[Символы] {symbols[rand.Next(symbols.Length)]}");
                        Console.ResetColor();
                    }
                    Thread.Sleep(50);
                }
            });
            symbolThread.Priority = symbolPriority;

            Console.WriteLine("\nЗапуск потоков... Нажмите любую клавишу для остановки\n");

            numThread.Start();
            letterThread.Start();
            symbolThread.Start();

            Console.ReadKey();
            running = false;

            numThread.Join();
            letterThread.Join();
            symbolThread.Join();

            Console.WriteLine("\nПотоки остановлены. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task2()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 2: Копирование файла ===\n");

            Console.Write("Путь к исходному файлу: ");
            string sourcePath = Console.ReadLine();

            Console.Write("Путь для копирования: ");
            string destPath = Console.ReadLine();

            Console.Write("Количество потоков: ");
            int threadCount = int.Parse(Console.ReadLine());

            if (!File.Exists(sourcePath))
            {
                Console.WriteLine("Исходный файл не найден!");
                Console.ReadKey();
                return;
            }

            FileInfo fileInfo = new FileInfo(sourcePath);
            long fileSize = fileInfo.Length;
            long chunkSize = fileSize / threadCount;

            List<Thread> threads = new List<Thread>();
            int completedChunks = 0;
            object locker = new object();

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i;
                long start = threadId * chunkSize;
                long end = (threadId == threadCount - 1) ? fileSize : start + chunkSize;
                long length = end - start;

                Thread thread = new Thread(() => {
                    try
                    {
                        byte[] buffer = new byte[8192];
                        using (FileStream source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
                        using (FileStream dest = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                        {
                            source.Seek(start, SeekOrigin.Begin);
                            dest.Seek(start, SeekOrigin.Begin);

                            long remaining = length;
                            while (remaining > 0)
                            {
                                int read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                                dest.Write(buffer, 0, read);
                                remaining -= read;
                            }
                        }

                        lock (locker)
                        {
                            completedChunks++;
                            double progress = (double)completedChunks / threadCount * 100;
                            Console.WriteLine($"Прогресс: {progress:F2}%");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка в потоке {threadId}: {ex.Message}");
                    }
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine($"\nКопирование завершено! Файл сохранен: {destPath}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task3()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 3: Копирование файла с паузой и остановкой ===\n");

            Console.Write("Путь к исходному файлу: ");
            string sourcePath = Console.ReadLine();

            Console.Write("Путь для копирования: ");
            string destPath = Console.ReadLine();

            Console.Write("Количество потоков: ");
            int threadCount = int.Parse(Console.ReadLine());

            if (!File.Exists(sourcePath))
            {
                Console.WriteLine("Исходный файл не найден!");
                Console.ReadKey();
                return;
            }

            FileInfo fileInfo = new FileInfo(sourcePath);
            long fileSize = fileInfo.Length;
            long chunkSize = fileSize / threadCount;

            List<Thread> threads = new List<Thread>();
            int completedChunks = 0;
            bool paused = false;
            bool stopped = false;
            object locker = new object();

            Thread controlThread = new Thread(() => {
                while (!stopped)
                {
                    Console.WriteLine("\nУправление: P - пауза/продолжить, S - остановка, Q - выход");
                    char key = Console.ReadKey(true).KeyChar;

                    switch (char.ToLower(key))
                    {
                        case 'p':
                            lock (locker)
                            {
                                paused = !paused;
                                Console.WriteLine(paused ? "Копирование приостановлено" : "Копирование продолжено");
                                Monitor.PulseAll(locker);
                            }
                            break;
                        case 's':
                            lock (locker)
                            {
                                stopped = true;
                                Console.WriteLine("Остановка копирования...");
                                Monitor.PulseAll(locker);
                            }
                            break;
                        case 'q':
                            lock (locker)
                            {
                                stopped = true;
                                Monitor.PulseAll(locker);
                            }
                            return;
                    }
                }
            });
            controlThread.IsBackground = true;
            controlThread.Start();

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i;
                long start = threadId * chunkSize;
                long end = (threadId == threadCount - 1) ? fileSize : start + chunkSize;
                long length = end - start;

                Thread thread = new Thread(() => {
                    try
                    {
                        byte[] buffer = new byte[8192];
                        using (FileStream source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
                        using (FileStream dest = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                        {
                            source.Seek(start, SeekOrigin.Begin);
                            dest.Seek(start, SeekOrigin.Begin);

                            long remaining = length;
                            long currentPosition = 0;

                            while (remaining > 0 && !stopped)
                            {
                                lock (locker)
                                {
                                    while (paused && !stopped)
                                    {
                                        Monitor.Wait(locker);
                                    }
                                }

                                if (stopped) break;

                                int read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                                dest.Write(buffer, 0, read);
                                remaining -= read;
                                currentPosition += read;
                            }
                        }

                        lock (locker)
                        {
                            completedChunks++;
                            double progress = (double)completedChunks / threadCount * 100;
                            Console.WriteLine($"Прогресс: {progress:F2}%");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }

            if (stopped)
            {
                Console.WriteLine("Копирование остановлено пользователем");
                if (File.Exists(destPath))
                    File.Delete(destPath);
            }
            else
            {
                Console.WriteLine($"Копирование завершено! Файл сохранен: {destPath}");
            }

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task4()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 4: Копирование директории ===\n");

            Console.Write("Путь к исходной директории: ");
            string sourceDir = Console.ReadLine();

            Console.Write("Путь для копирования: ");
            string destDir = Console.ReadLine();

            Console.Write("Количество потоков: ");
            int threadCount = int.Parse(Console.ReadLine());

            if (!Directory.Exists(sourceDir))
            {
                Console.WriteLine("Исходная директория не найдена!");
                Console.ReadKey();
                return;
            }

            Directory.CreateDirectory(destDir);

            string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            int totalFiles = files.Length;
            int completedFiles = 0;
            object locker = new object();

            List<Thread> threads = new List<Thread>();
            Queue<string> fileQueue = new Queue<string>(files);

            for (int i = 0; i < threadCount; i++)
            {
                Thread thread = new Thread(() => {
                    while (true)
                    {
                        string sourceFile = null;
                        lock (locker)
                        {
                            if (fileQueue.Count == 0) break;
                            sourceFile = fileQueue.Dequeue();
                        }

                        try
                        {
                            string relativePath = sourceFile.Substring(sourceDir.Length);
                            string destFile = destDir + relativePath;

                            Directory.CreateDirectory(Path.GetDirectoryName(destFile));
                            File.Copy(sourceFile, destFile, true);

                            lock (locker)
                            {
                                completedFiles++;
                                double progress = (double)completedFiles / totalFiles * 100;
                                Console.WriteLine($"Прогресс: {progress:F2}% ({completedFiles}/{totalFiles})");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка копирования {sourceFile}: {ex.Message}");
                        }
                    }
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine($"\nКопирование директории завершено! Файлов скопировано: {completedFiles}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task5()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 5: Копирование директории с паузой и остановкой ===\n");

            Console.Write("Путь к исходной директории: ");
            string sourceDir = Console.ReadLine();

            Console.Write("Путь для копирования: ");
            string destDir = Console.ReadLine();

            Console.Write("Количество потоков: ");
            int threadCount = int.Parse(Console.ReadLine());

            if (!Directory.Exists(sourceDir))
            {
                Console.WriteLine("Исходная директория не найдена!");
                Console.ReadKey();
                return;
            }

            Directory.CreateDirectory(destDir);

            string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            int totalFiles = files.Length;
            int completedFiles = 0;
            bool paused = false;
            bool stopped = false;
            object locker = new object();

            Queue<string> fileQueue = new Queue<string>(files);

            Thread controlThread = new Thread(() => {
                while (!stopped)
                {
                    Console.WriteLine("\nУправление: P - пауза/продолжить, S - остановка, Q - выход");
                    char key = Console.ReadKey(true).KeyChar;

                    switch (char.ToLower(key))
                    {
                        case 'p':
                            lock (locker)
                            {
                                paused = !paused;
                                Console.WriteLine(paused ? "Копирование приостановлено" : "Копирование продолжено");
                                Monitor.PulseAll(locker);
                            }
                            break;
                        case 's':
                            lock (locker)
                            {
                                stopped = true;
                                Console.WriteLine("Остановка копирования...");
                                Monitor.PulseAll(locker);
                            }
                            break;
                        case 'q':
                            lock (locker)
                            {
                                stopped = true;
                                Monitor.PulseAll(locker);
                            }
                            return;
                    }
                }
            });
            controlThread.IsBackground = true;
            controlThread.Start();

            List<Thread> threads = new List<Thread>();

            for (int i = 0; i < threadCount; i++)
            {
                Thread thread = new Thread(() => {
                    while (!stopped)
                    {
                        string sourceFile = null;
                        lock (locker)
                        {
                            if (fileQueue.Count == 0) break;
                            sourceFile = fileQueue.Dequeue();
                        }

                        lock (locker)
                        {
                            while (paused && !stopped)
                            {
                                Monitor.Wait(locker);
                            }
                        }

                        if (stopped) break;

                        try
                        {
                            string relativePath = sourceFile.Substring(sourceDir.Length);
                            string destFile = destDir + relativePath;

                            Directory.CreateDirectory(Path.GetDirectoryName(destFile));
                            File.Copy(sourceFile, destFile, true);

                            lock (locker)
                            {
                                completedFiles++;
                                double progress = (double)completedFiles / totalFiles * 100;
                                Console.WriteLine($"Прогресс: {progress:F2}% ({completedFiles}/{totalFiles})");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                    }
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }

            if (stopped)
            {
                Console.WriteLine("Копирование остановлено пользователем");
                if (Directory.Exists(destDir))
                    Directory.Delete(destDir, true);
            }
            else
            {
                Console.WriteLine($"Копирование директории завершено! Файлов скопировано: {completedFiles}");
            }

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task6()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 6: Факториал числа ===\n");

            Console.Write("Введите число: ");
            int number = int.Parse(Console.ReadLine());

            if (number < 0)
            {
                Console.WriteLine("Факториал отрицательного числа не определен!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Вычисление факториала...");

            var result = Task<long>.Run(() => {
                long fact = 1;
                for (int i = 2; i <= number; i++)
                {
                    fact *= i;
                    Thread.Sleep(10);
                }
                return fact;
            });

            while (!result.IsCompleted)
            {
                Console.Write(".");
                Thread.Sleep(100);
            }

            Console.WriteLine($"\n\n{number}! = {result.Result}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task7()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 7: Степень числа ===\n");

            Console.Write("Введите число: ");
            double number = double.Parse(Console.ReadLine());

            Console.Write("Введите степень: ");
            int power = int.Parse(Console.ReadLine());

            Console.WriteLine("Вычисление степени...");

            var result = Task<double>.Run(() => {
                double resultPower = 1;
                int absPower = Math.Abs(power);
                for (int i = 0; i < absPower; i++)
                {
                    resultPower *= number;
                    Thread.Sleep(10);
                }
                return power >= 0 ? resultPower : 1 / resultPower;
            });

            while (!result.IsCompleted)
            {
                Console.Write(".");
                Thread.Sleep(100);
            }

            Console.WriteLine($"\n\n{number}^{power} = {result.Result}");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void Task8()
        {
            Console.Clear();
            Console.WriteLine("=== Задание 8: Анализ текста ===\n");

            Console.Write("Введите текст: ");
            string text = Console.ReadLine();

            Console.WriteLine("Анализ текста...");

            var vowelsTask = Task.Run(() => {
                char[] vowels = "аеёиоуыэюяaeiouAEIOUАЕЁИОУЫЭЮЯ".ToCharArray();
                return text.Count(c => vowels.Contains(c));
            });

            var consonantsTask = Task.Run(() => {
                char[] consonants = "бвгджзйклмнпрстфхцчшщъьБВГДЖЗЙКЛМНПРСТФХЦЧШЩЪЬbcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ".ToCharArray();
                return text.Count(c => consonants.Contains(c));
            });

            var symbolsTask = Task.Run(() => {
                return text.Count(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
            });

            Task.WaitAll(vowelsTask, consonantsTask, symbolsTask);

            Console.WriteLine($"\nРезультаты анализа:");
            Console.WriteLine($"Гласных букв: {vowelsTask.Result}");
            Console.WriteLine($"Согласных букв: {consonantsTask.Result}");
            Console.WriteLine($"Символов: {symbolsTask.Result}");
            Console.WriteLine($"Общая длина: {text.Length}");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}