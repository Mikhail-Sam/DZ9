using System;
using Tumakov.ACipherr;
using Tumakov.BCipherr;
using Tumakov.Figures;

namespace MyApp
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("     Упражнение 10.1");
            var myText = "Привет мир!";
            Console.WriteLine($"Исходный текст: {myText}");

            var aCipher = new ACipher();
            var bCipher = new BCipher();

            // 1 шифр
            var encryptedA = aCipher.Encode(myText); //зашифрованный
            var decryptedA = aCipher.Decode(encryptedA);
            Console.WriteLine($"ACipher:");
            Console.WriteLine($"Зашифрованный текст: {encryptedA}");
            Console.WriteLine($"Расшифрованный текст: {decryptedA}");

            // 2 шифр
            var encryptedB = bCipher.Encode(myText);
            var decryptedB = bCipher.Decode(encryptedB);
            Console.WriteLine($"BCipher:");
            Console.WriteLine($"Зашифрованный текст: {encryptedB}");
            Console.WriteLine($"Расшифрованный текст: {decryptedB}");

            Console.WriteLine(string.Empty);
            Console.WriteLine("Домашнее задание 10.1");
            var point = new Point(10, 10);
            var circle = new Circle(5, 20, 20);
            var rectangle = new Rectangle(8, 6, 30, 30);

            Console.WriteLine("До изменений:");
            point.Draw();       // Точка
            circle.Draw();      // Окружность
            rectangle.Draw();   // Прямоугольник

            point.MoveHorizontal(-5);           // Двигаем точку по горизонтали
            circle.MoveVertical(10);            // Двигаем окружность вверх
            rectangle.ChangeColor("Green");     // Меняем цвет прямоугольнику

            Console.WriteLine("После изменений:");
            point.Draw();       // Точка
            circle.Draw();      // Окружность
            rectangle.Draw();
        }
    }
}