using System.Security.Cryptography.X509Certificates;

namespace ConsoleAppCFFTask8
{
    public class Program
    {
        public delegate bool ProductFilter(Product product);
        static void Main(string[] args)
        {
            List<IPayment> payments = new List<IPayment>();
            CashPayment cashPayment = new CashPayment(1000);
            CardPayment cardPayment = new CardPayment(1500);
            payments.Add(cashPayment);
            payments.Add(cardPayment);
            //cashPayment.Pay(0);
            //cashPayment.GetPaymentInfo();
            //cardPayment.Pay(1);
            //cardPayment.GetPaymentInfo();
            foreach (IPayment payment in payments)
            {
                payment.Pay(100);
                payment.GetPaymentInfo();
            }
            InMemoryRepository<Student> students = new InMemoryRepository<Student>();
            Student s1 = new Student(1, "Ali", "Aliyev");
            Student s2 = new Student(2, "Leyla", "Huseynova");
            Student s3 = new Student(3, "Murad", "Memmedov");

            students.Add(s1);
            students.Add(s2);
            students.Add(s3);

            Console.WriteLine("Students after adding:");
            foreach (var st in students.GetAll())
            {
                Console.WriteLine($"{st.Id} - {st.Name} {st.Surname}");
            }

            students.Remove(s2);

            Console.WriteLine($"\nStudents after removing {s2.Name}:");
            foreach (var st in students.GetAll())
            {
                Console.WriteLine($"{st.Id} - {st.Name} {st.Surname}");
            }
            List<Product> products = new List<Product>()
            {
                 new Product(1, "Laptop", 1500),
                 new Product(2, "Mouse", 25),
                 new Product(3, "Keyboard", 45),
                 new Product(4, "Monitor", 300),
                 new Product(5, "Phone", 900)
            };

            
            ProductFilter expensiveFilter = p => p.Price > 100;

            
            ProductFilter nameContainsO = p => p.Name.ToLower().Contains("o");

            
            ProductFilter cheapFilter = p => p.Price < 100;

            Console.WriteLine("Expensive products (>100):");
            foreach (var p in FilterProducts(products, expensiveFilter))
                Console.WriteLine($"{p.Name} - {p.Price}");

            Console.WriteLine("\nProducts containing 'o':");
            foreach (var p in FilterProducts(products, nameContainsO))
                Console.WriteLine($"{p.Name} - {p.Price}");

            Console.WriteLine("\nCheap products (<100):");
            foreach (var p in FilterProducts(products, cheapFilter))
                Console.WriteLine($"{p.Name} - {p.Price}");
        }
        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> filtered = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                    filtered.Add(product);
            }

            return filtered;
        }

    }

}

