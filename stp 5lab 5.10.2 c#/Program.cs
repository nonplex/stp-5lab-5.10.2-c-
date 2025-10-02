using System;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;
using System.Globalization;

// по зд: Вспомогательный класс - номер в гостинице
public class HotelNumber
{
    // по зд: Закрытые поля класса
    private int ploshad;
    private double stoimost;

    // по зд: Конструктор по умолчанию для сериализации
    public HotelNumber() { }

    // по зд: Метод инициализации всех полей
    public void Init(int ploshad, double stoimost)
    {
        // по зд: Защита от некорректных данных
        if (ploshad <= 0)
            throw new ArgumentException("Площадь должна быть положительной");
        if (stoimost < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной");

        this.ploshad = ploshad;
        this.stoimost = stoimost;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        Console.Write("Введите площадь номера (м²): ");
        int pl = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите стоимость проживания в сутки: ");
        double st = Convert.ToDouble(Console.ReadLine());
        Init(pl, st);
    }

    // по зд: Вывод на экран всех полей
    public void Display()
    {
        Console.WriteLine($"Площадь: {ploshad} м², Стоимость: {stoimost:F2} руб/сутки");
    }

    // по зд: Метод вычисления привлекательности для экономных туристов
    public double Privlekatelnost()
    {
        // по зд: Защита от деления на ноль
        if (ploshad == 0)
        {
            // Возвращаем специальное значение "бесконечность"
            return double.PositiveInfinity;
        }
        return stoimost / ploshad;
    }

    // по зд: Геттеры для доступа к приватным полям
    public int GetPloshad() { return ploshad; }
    public double GetStoimost() { return stoimost; }

    // по зд: Публичные свойства для сериализации
    public int Ploshad { get { return ploshad; } set { ploshad = value; } }
    public double Stoimost { get { return stoimost; } set { stoimost = value; } }
}

// по зд: Основной класс - гостиница
[Serializable] // Для XML сериализации
public class Hotel
{
    // по зд: Поля класса
    private string nazvanie;
    private HotelNumber nomer1;
    private HotelNumber nomer2;
    private HotelNumber nomer3;
    private int dlitelnostSezona;

    // по зд: Конструктор по умолчанию для сериализации
    public Hotel() { }

    // по зд: Метод инициализации всех полей
    public void Init(string nazvanie, HotelNumber n1, HotelNumber n2, HotelNumber n3, int dlitelnost)
    {
        this.nazvanie = nazvanie;
        this.nomer1 = n1;
        this.nomer2 = n2;
        this.nomer3 = n3;

        // по зд: Защита от некорректной длительности сезона
        if (dlitelnost <= 0)
            throw new ArgumentException("Длительность сезона должна быть положительной");
        this.dlitelnostSezona = dlitelnost;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        Console.Write("Введите название гостиницы: ");
        this.nazvanie = Console.ReadLine();

        Console.WriteLine("\n--- Ввод данных для номера 1 ---");
        this.nomer1 = new HotelNumber();
        nomer1.Read();

        Console.WriteLine("\n--- Ввод данных для номера 2 ---");
        this.nomer2 = new HotelNumber();
        nomer2.Read();

        Console.WriteLine("\n--- Ввод данных для номера 3 ---");
        this.nomer3 = new HotelNumber();
        nomer3.Read();

        Console.Write("Введите длительность туристского сезона (дней): ");
        int dl = Convert.ToInt32(Console.ReadLine());

        if (dl <= 0)
            throw new ArgumentException("Длительность сезона должна быть положительной");
        this.dlitelnostSezona = dl;
    }

    // по зд: Вывод на экран всех полей
    public void Display()
    {
        Console.WriteLine($"Гостиница: {nazvanie}");
        Console.WriteLine($"Длительность сезона: {dlitelnostSezona} дней");

        Console.WriteLine("--- Номер 1 ---");
        nomer1.Display();
        double privl1 = nomer1.Privlekatelnost();
        Console.WriteLine($"Привлекательность: {(double.IsPositiveInfinity(privl1) ? "Бесконечность (площадь = 0)" : privl1.ToString("F4"))}");

        Console.WriteLine("--- Номер 2 ---");
        nomer2.Display();
        double privl2 = nomer2.Privlekatelnost();
        Console.WriteLine($"Привлекательность: {(double.IsPositiveInfinity(privl2) ? "Бесконечность (площадь = 0)" : privl2.ToString("F4"))}");

        Console.WriteLine("--- Номер 3 ---");
        nomer3.Display();
        double privl3 = nomer3.Privlekatelnost();
        Console.WriteLine($"Привлекательность: {(double.IsPositiveInfinity(privl3) ? "Бесконечность (площадь = 0)" : privl3.ToString("F4"))}");
    }

    // по зд: Метод вычисления общего ожидаемого дохода гостиницы за сезон
    public double ObshiyDohod()
    {
        double dohodNomer1 = nomer1.GetStoimost() * dlitelnostSezona;
        double dohodNomer2 = nomer2.GetStoimost() * dlitelnostSezona;
        double dohodNomer3 = nomer3.GetStoimost() * dlitelnostSezona;
        return dohodNomer1 + dohodNomer2 + dohodNomer3;
    }

    // по зд: Метод определения самого привлекательного номера
    public HotelNumber SamiyPrivlekatelniyNomer()
    {
        double privlek1 = nomer1.Privlekatelnost();
        double privlek2 = nomer2.Privlekatelnost();
        double privlek3 = nomer3.Privlekatelnost();

        // по зд: Самый привлекательный - с наименьшим значением (цена/площадь)
        // Нужно учитывать, что double.PositiveInfinity больше любого конечного числа
        if (double.IsPositiveInfinity(privlek1)) privlek1 = double.MaxValue;
        if (double.IsPositiveInfinity(privlek2)) privlek2 = double.MaxValue;
        if (double.IsPositiveInfinity(privlek3)) privlek3 = double.MaxValue;

        if (privlek1 <= privlek2 && privlek1 <= privlek3)
            return nomer1;
        else if (privlek2 <= privlek1 && privlek2 <= privlek3)
            return nomer2;
        else
            return nomer3;
    }

    // по зд: Публичные свойства для XML сериализации
    public string Nazvanie { get { return nazvanie; } set { nazvanie = value; } }
    public HotelNumber Nomer1 { get { return nomer1; } set { nomer1 = value; } }
    public HotelNumber Nomer2 { get { return nomer2; } set { nomer2 = value; } }
    public HotelNumber Nomer3 { get { return nomer3; } set { nomer3 = value; } }
    public int DlitelnostSezona { get { return dlitelnostSezona; } set { dlitelnostSezona = value; } }
}

// по зд: Основной класс программы
class Program
{
    static void Main(string[] args)
    {
        // по зд: Установка русской локализации
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Система управления гостиницей ===");

        Hotel gostinica = new Hotel();

        try
        {
            // по зд: Ввод данных гостиницы
            gostinica.Read();

            // по зд: Вывод информации о гостинице
            Console.WriteLine("\n=== Информация о гостинице ===");
            gostinica.Display();

            // по зд: Демонстрация вычисления общего дохода
            Console.WriteLine("\n=== Финансовые показатели ===");
            double obshiyDohod = gostinica.ObshiyDohod();
            Console.WriteLine($"Общий ожидаемый доход за сезон: {obshiyDohod:F2} руб.");

            // по зд: Демонстрация поиска самого привлекательного номера
            Console.WriteLine("\n=== Анализ привлекательности номеров ===");
            HotelNumber luchshiyNomer = gostinica.SamiyPrivlekatelniyNomer();
            Console.Write("Самый привлекательный номер для экономных туристов: ");
            luchshiyNomer.Display();
            double privl = luchshiyNomer.Privlekatelnost();
            Console.WriteLine($"Коэффициент привлекательности: {(double.IsPositiveInfinity(privl) ? "Бесконечность (площадь = 0)" : privl.ToString("F4"))}");

            // по зд: Создание массива вспомогательных объектов
            HotelNumber[] hotelNumbers = new HotelNumber[3];
            hotelNumbers[0] = gostinica.Nomer1; // Используем свойства
            hotelNumbers[1] = gostinica.Nomer2; // Используем свойства
            hotelNumbers[2] = gostinica.Nomer3; // Используем свойства

            // по зд: JSON (бинарная) сериализация массива вспомогательных объектов
            string jsonFilePath = "hotel_numbers.json";
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true // Для красивого форматирования
            };
            string jsonString = JsonSerializer.Serialize(hotelNumbers, options);
            File.WriteAllText(jsonFilePath, jsonString);
            Console.WriteLine($"\n=== JSON (бинарная) сериализация ===");
            Console.WriteLine($"Массив вспомогательных объектов сохранен в файл: {jsonFilePath}");

            // по зд: JSON (бинарная) десериализация массива вспомогательных объектов
            string jsonFromFile = File.ReadAllText(jsonFilePath);
            HotelNumber[] deserializedHotelNumbers = JsonSerializer.Deserialize<HotelNumber[]>(jsonFromFile, options);
            Console.WriteLine("Массив вспомогательных объектов загружен из файла");
            Console.WriteLine("=== Данные из десериализованного массива ===");
            for (int i = 0; i < deserializedHotelNumbers.Length; i++)
            {
                Console.WriteLine($"Номер {i + 1}:");
                deserializedHotelNumbers[i].Display();
                double privlDeser = deserializedHotelNumbers[i].Privlekatelnost();
                Console.WriteLine($"Привлекательность: {(double.IsPositiveInfinity(privlDeser) ? "Бесконечность (площадь = 0)" : privlDeser.ToString("F4"))}");
            }

            // по зд: XML сериализация основного объекта
            string xmlFilePath = "hotel.xml";
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Hotel));
            using (FileStream fs = new FileStream(xmlFilePath, FileMode.Create))
            {
                xmlSerializer.Serialize(fs, gostinica);
            }
            Console.WriteLine($"\n=== XML сериализация ===");
            Console.WriteLine($"Объект основного класса сохранен в файл: {xmlFilePath}");

            // по зд: XML десериализация основного объекта
            Hotel deserializedHotel;
            using (FileStream fs = new FileStream(xmlFilePath, FileMode.Open))
            {
                deserializedHotel = (Hotel)xmlSerializer.Deserialize(fs);
            }
            Console.WriteLine("Объект основного класса загружен из файла");
            Console.WriteLine("=== Данные из десериализованного объекта ===");
            deserializedHotel.Display();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}