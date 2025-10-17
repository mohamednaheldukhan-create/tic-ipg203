using System.ComponentModel.DataAnnotations;
using static System.Formats.Asn1.AsnWriter;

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
