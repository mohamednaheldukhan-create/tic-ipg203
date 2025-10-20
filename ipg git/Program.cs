using System;
using System.Collections.Generic;

// 1. واجهة (Interface) للتجريد
interface IPhone
{
    void DisplayInfo();
}

// فئة مجردة (Abstract Class) تطبق الواجهة
abstract class Phone : IPhone
{
    // 3. التغليف (Encapsulation)
    private int id;
    private string model;
    private double price;

    public int Id { get { return id; } } // للقراءة فقط
    public string Model { get { return model; } set { model = value; } }
    public double Price { get { return price; } protected set { price = value; } }

    // مُنشئ يحافظ على المعرف الفريد
    protected Phone(int id, string model, double price)
    {
        this.id = id;
        this.model = model;
        this.price = price;
    }

    // دالة مجردة لإعادة تعريفها في الفئات الفرعية
    public abstract void DisplayInfo();
}

// 2. الوراثة وتعدد الأشكال (Inheritance & Polymorphism)
class Samsung : Phone
{
    public Samsung(int id, string model, double price) : base(id, model, price) { }
    public override void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] Samsung {Model} - {Price}$");
    }
}

class iPhone : Phone
{
    public iPhone(int id, string model, double price) : base(id, model, price) { }
    public override void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] Apple iPhone {Model} - {Price}$");
    }
}

class Huawei : Phone
{
    public Huawei(int id, string model, double price) : base(id, model, price) { }
    public override void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] Huawei {Model} - {Price}$");
    }
}

// 4. التفويض والأحداث (Delegates & Events)
delegate void PriceShownHandler(Phone phone);

class Store
{
    public event PriceShownHandler OnPriceShown;
    public List<Phone> Phones { get; } = new List<Phone>();

    public void AddPhone(Phone p)
    {
        Phones.Add(p);
        Program.TotalPhones++;
    }

    public void ShowAll()
    {
        foreach (var p in Phones)
            p.DisplayInfo();
    }

    public void ShowPriceById(int id)
    {
        var p = Phones.Find(x => x.Id == id);
        if (p != null)
            OnPriceShown?.Invoke(p);
        else
            Console.WriteLine("There is no phone with this number.");
    }
}

// 5. الفئة الساكنة (Static Class)
static class Validator
{
    public static bool IsValidId(int id) => id > 0;
}

class Program
{
    public static int TotalPhones { get; set; } = 0;

    static void Main()
    {
        bool esc = true;
        do
        {
            var store = new Store();
            store.OnPriceShown += (p) => Console.WriteLine($"\n Phone price {p.Model} is {p.Price}$\n");

            // إضافة الهواتف
            store.AddPhone(new Samsung(1, "S24 Ultra", 1100));
            store.AddPhone(new iPhone(2, "15 Pro Max", 1300));
            store.AddPhone(new Huawei(3, "Pura 70", 950));

            Console.WriteLine(" List of available phones:\n");
            store.ShowAll();

            Console.WriteLine($"\nNumber of available phones: {TotalPhones}\n");

            // إدخال المستخدم

            Console.Write("Choose the phone number to see its price Or choose (0) to exit: ");
            string enter = Console.ReadLine();
            if (int.TryParse(enter, out int id) && Validator.IsValidId(id))
                store.ShowPriceById(id);
            else if (int.Parse(enter) == 0)
                esc = false;

            else
                Console.WriteLine(" The number is invalid ");

        } while (esc);
    }
}
