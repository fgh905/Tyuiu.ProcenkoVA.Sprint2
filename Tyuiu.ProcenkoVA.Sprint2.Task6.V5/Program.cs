using Tyuiu.ProcenkoVA.Sprint2.Task6.V5.Lib;

namespace Tyuiu.ProcenkoVA.Sprint2.Task6.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.Title = "Спринт #2 | Выполнил: Проценко В. А. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Получение результата из switch                                    *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Проценко В. А.                                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая использует сокращенную форму записи         *");
            Console.WriteLine("* оператора switch вычисляет требуемое значение и возвращает результат.   *");
            Console.WriteLine("* Условие: Игральным картам условно присвоены следующие порядковые        *");
            Console.WriteLine("* номера в зависимости от их достоинства: «валету» — 11, «даме» — 12,      *");
            Console.WriteLine("* «королю» — 13, «тузу» — 14. Порядковые номера остальных карт            *");
            Console.WriteLine("* соответствуют их названиям («шестерка», «девятка» и т. п.). По          *");
            Console.WriteLine("* заданному номеру карты k (6 <=k <= 14) определить достоинство           *");
            Console.WriteLine("* соответствующей карты.                                                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите номер карты (от 6 до 14): ");
            int numCard = Convert.ToInt32(Console.ReadLine());

            DataService ds = new DataService();
            string res;

            if ((numCard < 6) || (numCard > 14))
            {
                res = "Введено неверное значение!";
            }
            else
            {
                res = "Достоинство карты: " + ds.FindCardValue(numCard);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(res);

            Console.ReadKey();
        }
    }
}
