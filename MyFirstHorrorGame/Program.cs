using System;

namespace MyFirstHorrorGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Начало игры
            Console.WriteLine("=== МОЯ ПЕРВАЯ ХОРРОР ИГРА ===");
            Console.WriteLine();
            Console.WriteLine("Привет! Это моя первая игра на C#.");
            Console.WriteLine("Надеюсь, тебе понравится!");
            Console.WriteLine();

            // Первый выбор
            Console.WriteLine("Ты сидишь дома одни. Вдруг звонит телефон.");
            Console.WriteLine("Что будешь делать?");
            Console.WriteLine("1. Ответить на звонок");
            Console.WriteLine("2. Проигнорировать");
            Console.Write("Введи 1 или 2: ");

            string otvet1 = Console.ReadLine();

            if (otvet1 == "1")
            {
                // Если ответил
                Console.WriteLine();
                Console.WriteLine("Ты берешь трубку...");
                Console.WriteLine("Голос: Привет, это Артем из школы!");
                Console.WriteLine("Забыл меня? Давно не виделись!");
                Console.WriteLine();

                // Второй выбор
                Console.WriteLine("Что ответишь?");
                Console.WriteLine("1. Конечно помню! Как дела?");
                Console.WriteLine("2. Извини, я занят");
                Console.Write("Введи 1 или 2: ");

                string otvet2 = Console.ReadLine();

                if (otvet2 == "1")
                {
                    // Если согласился
                    Console.WriteLine();
                    Console.WriteLine("Артем: Отлично! Завтра встреча выпускников.");
                    Console.WriteLine("Приходи в старый дом на Тенистой улице.");
                    Console.WriteLine("Ты записал адрес и согласился.");
                    Console.WriteLine();

                    // Третий выбор
                    Console.WriteLine("=== НА СЛЕДУЮЩИЙ ДЕНЬ ===");
                    Console.WriteLine("Ты приехал по адресу. Дом выглядит страшно.");
                    Console.WriteLine("Что будешь делать?");
                    Console.WriteLine("1. Войти в дом");
                    Console.WriteLine("2. Вернуться домой");
                    Console.Write("Введи 1 или 2: ");

                    string otvet3 = Console.ReadLine();

                    if (otvet3 == "1")
                    {
                        // Если вошел в дом
                        Console.WriteLine();
                        Console.WriteLine("Ты входишь в дом. Внутри темно и холодно.");
                        Console.WriteLine("Видишь своих одноклассников... но что-то не так.");
                        Console.WriteLine("Они все смотрят на тебя и не двигаются.");
                        Console.WriteLine();

                        // Четвертый выбор
                        Console.WriteLine("Что будешь делать?");
                        Console.WriteLine("1. Поздороваться");
                        Console.WriteLine("2. Бежать обратно");
                        Console.Write("Введи 1 или 2: ");

                        string otvet4 = Console.ReadLine();

                        if (otvet4 == "1")
                        {
                            // Если поздоровался
                            Console.WriteLine();
                            Console.WriteLine("Ты говоришь 'Привет всем!'");
                            Console.WriteLine("Но никто не отвечает...");
                            Console.WriteLine("Вдруг Артем говорит странным голосом:");
                            Console.WriteLine("'Ты тоже стал одним из нас...'");
                            Console.WriteLine();
                            Console.WriteLine("=== ПЛОХАЯ КОНЦОВКА ===");
                            Console.WriteLine("Теперь ты останешься в этом доме навсегда.");
                        }
                        else if (otvet4 == "2")
                        {
                            // Если побежал обратно
                            Console.WriteLine();
                            Console.WriteLine("Ты бежишь к выходу!");
                            Console.WriteLine("Дверь захлопывается перед тобой...");
                            Console.WriteLine("Но ты находишь окно и выпрыгиваешь!");
                            Console.WriteLine("Ты спасся!");
                            Console.WriteLine();
                            Console.WriteLine("=== ХОРОШАЯ КОНЦОВКА ===");
                            Console.WriteLine("Ты выбрался из страшного дома!");
                        }
                        else
                        {
                            // Если ввел неправильно
                            Console.WriteLine();
                            Console.WriteLine("Ты так испугался, что замер на месте.");
                            Console.WriteLine("Пока ты думал, что делать...");
                            Console.WriteLine("Одноклассники окружили тебя.");
                            Console.WriteLine();
                            Console.WriteLine("=== КОНЕЦ ИГРЫ ===");
                        }
                    }
                    else if (otvet3 == "2")
                    {
                        // Если вернулся домой
                        Console.WriteLine();
                        Console.WriteLine("Ты решил не рисковать и поехал домой.");
                        Console.WriteLine("Дома ты включил телевизор и забыл об этом.");
                        Console.WriteLine();
                        Console.WriteLine("=== СКУЧНАЯ КОНЦОВКА ===");
                        Console.WriteLine("Иногда лучше не ходить на странные встречи.");
                    }
                    else
                    {
                        // Если ввел неправильно
                        Console.WriteLine();
                        Console.WriteLine("Ты долго стоял и думал...");
                        Console.WriteLine("Пока не стемнело и стало еще страшнее.");
                        Console.WriteLine("Ты просто уехал домой.");
                    }
                }
                else if (otvet2 == "2")
                {
                    // Если сказал что занят
                    Console.WriteLine();
                    Console.WriteLine("Ты сказал что занят и положил трубку.");
                    Console.WriteLine("Больше телефон не звонил.");
                    Console.WriteLine();
                    Console.WriteLine("=== НОРМАЛЬНАЯ КОНЦОВКА ===");
                    Console.WriteLine("Ты избежал неприятностей!");
                }
                else
                {
                    // Если ввел неправильно
                    Console.WriteLine();
                    Console.WriteLine("Ты что-то пробормотал в трубку...");
                    Console.WriteLine("Артем не понял и просто сбросил.");
                    Console.WriteLine("Ничего не произошло.");
                }
            }
            else if (otvet1 == "2")
            {
                // Если проигнорировал
                Console.WriteLine();
                Console.WriteLine("Ты не стал отвечать на звонок.");
                Console.WriteLine("Телефон звонил еще 2 раза, потом замолк.");
                Console.WriteLine("Ты продолжил смотреть телевизор.");
                Console.WriteLine();
                Console.WriteLine("=== САМАЯ СКУЧНАЯ КОНЦОВКА ===");
                Console.WriteLine("Иногда лучше ничего не делать!");
            }
            else
            {
                // Если ввел не 1 и не 2
                Console.WriteLine();
                Console.WriteLine("Ты не знал что делать и просто смотрел на телефон.");
                Console.WriteLine("В итоге он перестал звонить.");
                Console.WriteLine("Игра закончилась, даже не начавшись.");
            }

            // Конец игры
            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("Спасибо за игру! Это моя первая программа!");
            Console.WriteLine("Надеюсь, тебе понравилось!");
            Console.WriteLine("Нажми любую клавишу чтобы выйти...");
            Console.ReadKey();
        }
    }
}1