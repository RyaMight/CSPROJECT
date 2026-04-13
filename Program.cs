namespace Percabangan
{
    class Program
    {
        static void Main(string[] args)
        {
            string ulang = "y";

            while (ulang == "y" || ulang == "Y")
            {
                Console.WriteLine("=== Pilih StudyCase ===");
                Console.WriteLine("1. Study Case 45");
                Console.WriteLine("2. Study Case 46");
                Console.WriteLine("3. Study Case 47");
                Console.WriteLine("4. Study Case 48");
                Console.WriteLine("5. Study Case 49");
                Console.WriteLine("6. Study Case 50");
                Console.Write("\nPilih menu (1/2/3/4/5/6): ");

                int pilihan = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (pilihan)
                {
                    case 1:
                        Console.WriteLine("Study Case 45");
                        for (int i = 1; i <= 100; i++)
                        {
                            if (i == 25)
                            {
                                Console.WriteLine(i);
                                Console.WriteLine("Loop berhenti di angka 25!");
                                break;
                            }
                            Console.WriteLine(i);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Study Case 46");
                        for (int i = 1; i <= 100; i++)
                        {
                            if (i % 7 == 0)
                            {
                                Console.WriteLine("Angka pertama yang habis dibagi 7 adalah: " + i);
                                break;
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("Study Case 47");
                        int count = 0;
                        for (int i = 1; i <= 100; i++)
                        {
                            if (i % 9 == 0)
                            {
                                count++;
                                Console.WriteLine("Kelipatan ke-" + count + ": " + i);
                                if (count == 5)
                                {
                                    break;
                                }
                            }
                        }
                        break;

                    case 4:
                        Console.WriteLine("Study Case 48");
                        for (int i = 1; i <= 20; i++)
                        {
                            if (i % 5 == 0)
                            {
                                continue;
                            }
                            Console.WriteLine(i);
                        }
                        break;

                    case 5:
                        Console.WriteLine("Study Case 49");
                        for (int i = 0; i <= 20; i++)
                        {
                            if (i % 2 != 0)
                            {
                                continue;
                            }
                            Console.WriteLine(i);
                        }
                        break;

                    case 6:
                        Console.WriteLine("Study Case 50");
                        for (int i = 0; i <= 20; i++)
                        {
                            if (i % 3 == 0 || i % 5 == 0)
                            {
                                continue;
                            }
                            Console.WriteLine(i);
                        }
                        break;

                    default:
                        Console.WriteLine("Pilihan gak ono bro");
                        break;
                }

                Console.WriteLine();
                Console.Write("Apakah Anda ingin mengulang (y: ulang / n: selesai): ");
                ulang = Console.ReadLine();
                Console.WriteLine();
            }

            Console.WriteLine("Program selesai. Sampai jumpa!");
        }
    }
}