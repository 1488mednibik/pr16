using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace pr16
{

    internal class Program
    {
        class Hobby
        {
            string title;
            string typeOfActivity;
            double pricePerMonth;
            double childAge;
            string chilgGender;

            public string Title
            {
                set { title = value; }
                get { return title; }
            }
            public string TypeOfActivity
            {
                set { typeOfActivity = value; }
                get { return typeOfActivity; }
            }
            public double PricePerMonth
            {
                set { pricePerMonth = value; }
                get { return pricePerMonth; }
            }
            public double ChildAge
            {
                set { childAge = value; }
                get { return childAge; }
            }
            public string ChilgGender
            {
                set { chilgGender = value; }
                get { return chilgGender; }
            }
            public Hobby(string title, string typeOfActivity, double pricePerMonth, double childAge, string chilgGender)
            {
                this.title = title;
                this.typeOfActivity = typeOfActivity;
                this.pricePerMonth = pricePerMonth;
                this.childAge = childAge;
                this.chilgGender = chilgGender;
                Console.WriteLine($"Название хоби:{title}\nВид деятельности хоби:{typeOfActivity}\n" +
                    $"Стоимость в месяц:{pricePerMonth}\nВведите возраст ребенка: {childAge}\n" +
                    $"Введите пол ребёнка:{chilgGender}");
            }
        }
        static void Main(string[] args)
        {
            try
            {
                Console.BackgroundColor = ConsoleColor.Magenta;
                Console.ForegroundColor = ConsoleColor.Green;
                while (true)
                {
                    Console.Clear();
                    Console.Title = "Практическая работа №16 Классы";
                    Console.WriteLine("Здравствуйте! \nПрактическая работа № 16");
                    Console.Write("Введите название хобби: ");
                    string title = Console.ReadLine();
                    Console.Write("Введите вид деятельности хобби: ");
                    string typeOfActivity = Console.ReadLine();
                    Console.Write("Введите ценну занятий в месяц:");
                    double pricePerMonth = Double.Parse(Console.ReadLine());
                    Console.Write("Введите возраст ребенка: ");
                    double childAge = Double.Parse(Console.ReadLine());
                    Console.Write("Введите пол ребёнка: ");
                    string chilgGender = Console.ReadLine();
                    if (!String.IsNullOrEmpty(title))
                    {
                        Console.WriteLine("Хотите продолжить? (да/нет)");
                        string answer = Console.ReadLine();
                        Console.Clear();

                        if (answer.ToLower() != "да")
                        {
                            break;
                        }
                        
                    }
                    else
                    {                    
                        Console.WriteLine("\n\tВсё нужно было раньше думать\n");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                Console.WriteLine("\tспасибо за внимание");
                Console.WriteLine("\t    Досвидания");
            }
            catch (FormatException fEx)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine($"ошибка: {fEx.Message}");
                Console.ForegroundColor = ConsoleColor.Green;
            }
            catch (OverflowException oEx)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine($"ошибка: {oEx.Message}");
                Console.ForegroundColor = ConsoleColor.Green;
            }
            catch (Exception e)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine($"ошибка: {e.Message}");
                Console.ForegroundColor = ConsoleColor.Green;
            }
            Console.ReadKey();
        }
    }
}
