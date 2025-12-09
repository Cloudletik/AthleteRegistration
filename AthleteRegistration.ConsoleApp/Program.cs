using System;
using System.Collections.Generic;
using System.Linq;
using AthleteRegistration.Model;

namespace AthleteRegistration.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var logic = new AthleteLogic();
            logic.LoadAllData(); // тест данные

            while (true)
            {
                Console.WriteLine("\n=== Регистрация спортсменов на секции ===");
                Console.WriteLine("1. Добавить спортсмена");
                Console.WriteLine("2. Удалить спортсмена");
                Console.WriteLine("3. Найти спортсмена по ID");
                Console.WriteLine("4. Изменить спортсмена");
                Console.WriteLine("5. Показать всех спортсменов");
                Console.WriteLine("6. Сгруппировать по виду спорта");
                Console.WriteLine("7. Сгруппировать по весовым категориям");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите опцию: ");

                /// <summary>
                /// Чтение выбора пользователя
                /// </summary>

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": //ввод данных нового спортсмена
                        Console.Write("ФИО:"); 
                        string fullName = Console.ReadLine();
                        Console.Write("Пол (М/Ж):");
                        string gender = Console.ReadLine();
                        Console.Write("Вес (кг):");
                        double weight = double.Parse(Console.ReadLine());
                        Console.Write("Вид спорта:");
                        string sportType = Console.ReadLine();
                        logic.AddAthlete(fullName, gender, weight, sportType);
                        Console.WriteLine("Спортсмен создан!!");
                        break;

                    case "2": //удаление спортсмена по ID
                        Console.Write("ID для удаления: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        if (logic.DeleteAthlete(deleteId))
                            Console.WriteLine("Спортсмен удален!");
                        else
                            Console.WriteLine("Не найден!");
                        break;

                    case "3": //поиск спортсмена по ID
                        Console.Write("ID для чтения: ");
                        int readId = int.Parse(Console.ReadLine());
                        var athlete = logic.ReadAthlete(readId);
                        if (athlete != null)
                            Console.WriteLine(athlete);
                        else
                            Console.WriteLine("Не найден!");
                        break;

                    case "4"://обновление данных спортсмена
                        Console.Write("ID для обновления: ");
                        int updateId = int.Parse(Console.ReadLine());
                        Console.Write("Новое ФИО:");
                        string newFullName = Console.ReadLine(); if (string.IsNullOrEmpty(newFullName)) newFullName = null;
                        Console.Write("Новый пол:");
                        string newGender = Console.ReadLine(); if (string.IsNullOrEmpty(newGender)) newGender = null;
                        Console.Write("Новый вес:");
                        string weightStr = Console.ReadLine(); double? newWeight = null; if (!string.IsNullOrEmpty(weightStr)) newWeight = double.Parse(weightStr);
                        Console.Write("Новый вид спорта:");
                        string newSportType = Console.ReadLine(); if (string.IsNullOrEmpty(newSportType)) newSportType = null;
                        if (logic.UpdateAthlete(updateId, newFullName, newGender, newWeight, newSportType))
                            Console.WriteLine("Обновлено!");
                        else
                            Console.WriteLine("Не найден!");
                        break;

                    case "5": //вывод списка всех спортсменов
                        Console.WriteLine("\nВсе спортсмены:");
                        foreach (var a in logic.GetAllAthletes())
                        {
                            Console.WriteLine(a);
                        }
                        break;

                    case "6": //группировка спортсменов по виду спорта
                        var groups = logic.GroupAthletesBySportType();
                        Console.WriteLine("\nГруппировка по виду спорта:");
                        foreach (var group in groups)
                        {
                            Console.WriteLine($"{group.Key}:");
                            foreach (var a in group.Value)
                            {
                                Console.WriteLine($"  - {a}");
                            }
                        }
                        break;

                    case "7": //подсчет спортсменов по весовым категориям
                        var counts = logic.CountAthletesByCategory();
                        Console.WriteLine("\nПодсчет по категориям:");
                        foreach (var count in counts)
                        {
                            Console.WriteLine($"{count.Key}: {count.Value} спортсменов");
                        }
                        break;

                    case "0": //pавершение работы приложения
                        return;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }
    }
}