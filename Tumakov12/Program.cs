using System;
using TumakovLabs;

namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 11.1");
            FactoryBankAccount bankFactory = new FactoryBankAccount();

            try
            {
                string acc1 = bankFactory.CreateAccount("ACC001", "Иван Иванов");
                Console.WriteLine($"Создан счёт {acc1} для Ивана Иванова");
                Console.WriteLine($"Баланс счёта {acc1}: {bankFactory.GetBalance(acc1)}");

                string acc2 = bankFactory.CreateAccount("ACC002", "Марина Петрова", 1000m);
                Console.WriteLine($"Создан счёт {acc2} с начальным балансом 1000 рублей");
                Console.WriteLine($"Баланс счёта {acc2}: {bankFactory.GetBalance(acc2)}");

                bool isClosed = bankFactory.CloseAccount(acc1);
                if (isClosed)
                {
                    Console.WriteLine($"Счёт {acc1} успешно закрыт");
                }
                else
                {
                    Console.WriteLine($"Ошибка при закрытии счёта {acc1}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }

            Console.WriteLine("\nДомашнее задание 11.1");
            Building firstBuilding = Creator.CreateBuild(35.5, 12, 48, 2);
            Building secondBuilding = Creator.CreateBuild(15.0, 5);
            firstBuilding.ShowBuildingDetails();
            secondBuilding.ShowBuildingDetails();

            bool removed = Creator.RemoveBuild(secondBuilding.BuildingNumber);
            if (removed)
            {
                Console.WriteLine("Второе здание удалено");
            }
            else
            {
                Console.WriteLine("Ошибка удаления здания");
            }

            Console.WriteLine("\nУпражнение 12.1");
            MyBankAccount account1 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account2 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account3 = new MyBankAccount(500m, "Сергей Сидоров");

            Console.WriteLine("account1: " + account1.ToString());
            Console.WriteLine("account2: " + account2.ToString());
            Console.WriteLine("account3: " + account3.ToString());

            Console.WriteLine("account1 == account2: " + (account1 == account2));
            Console.WriteLine("account1 != account3: " + (account1 != account3));
            Console.WriteLine("account1.Equals(account2): " + account1.Equals(account2));

            Console.WriteLine("\nУпражнение 12.2");
            Rational frac1 = new Rational(1, 2);
            Rational frac2 = new Rational(3, 4);

            Console.WriteLine($"Сложение: {frac1} + {frac2} = {frac1 + frac2}");
            Console.WriteLine($"Вычитание: {frac1} - {frac2} = {frac1 - frac2}");
            Console.WriteLine($"Умножение: {frac1} * {frac2} = {frac1 * frac2}");
            Console.WriteLine($"Деление: {frac1} / {frac2} = {frac1 / frac2}");
            Console.WriteLine($"Остаток: {frac1} % {frac2} = {frac1 % frac2}");

            int integerPart = (int)frac1;
            float realPart = (float)frac1;
            Console.WriteLine($"Преобразование ({frac1}): int = {integerPart}, float = {realPart}");

            Console.WriteLine($"Инкремент: {++frac1}");
            Console.WriteLine($"Декремент: {--frac1}");

            Console.WriteLine($"frac1 == frac2: {frac1 == frac2}");
            Console.WriteLine($"frac1 != frac2: {frac1 != frac2}");
            Console.WriteLine($"frac1 > frac2: {frac1 > frac2}");
            Console.WriteLine($"frac1 < frac2: {frac1 < frac2}");
            Console.WriteLine($"frac1 >= frac2: {frac1 >= frac2}");
            Console.WriteLine($"frac1 <= frac2: {frac1 <= frac2}");

            Console.WriteLine("\nДомашнее задание 12.1");
            ComplexNumber num1 = new ComplexNumber(3, 4);
            ComplexNumber num2 = new ComplexNumber(-1, 2);

            Console.WriteLine("Сумма: " + (num1 + num2));
            Console.WriteLine("Разность: " + (num1 - num2));
            Console.WriteLine("Произведение: " + (num1 * num2));

            ComplexNumber equalNum = new ComplexNumber(3, 4);
            Console.WriteLine($"num1 == equalNum: {num1 == equalNum}");
            Console.WriteLine($"num1.Equals(equalNum): {num1.Equals(equalNum)}");

            Console.WriteLine("\nДомашнее задание 12.2");
            Book[] initialBooks = new Book[]
            {
                new Book("Война и мир", "Лев Толстой", "Альфа"),
                new Book("Преступление и наказание", "Федор Достоевский", "Омега"),
                new Book("Отцы и дети", "Иван Тургенев", "Зета")
            };

            Library library = new Library(initialBooks);

            Console.WriteLine("Исходный порядок книг:");
            foreach (Book book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\nСортировка по названию:");
            library.Sort(Library.CompareByTitle);
            foreach (Book book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\nСортировка по автору:");
            library.Sort(Library.CompareByAuthor);
            foreach (Book book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\nСортировка по издательству:");
            library.Sort(Library.CompareByPublisher);
            foreach (Book book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }
        }
    }
}

