Random random = new Random();

void FillPole(string[,] pole, int sizeI, int sizeJ, string empty_symbol)
{
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            pole[i, j] = empty_symbol;
        }
    }
}

void ShowPole(string[,] pole)
{
    for (int i = 0; i < pole.GetLength(0); i++)
    {
        for (int j = 0; j < pole.GetLength(1); j++)
        {
            Console.Write(pole[i, j] + " ");
        }
        Console.WriteLine();
    }
}

void User(string[,] pole, int sizeI, int sizeJ, string empty_symbol, string user_symbol)
{
    while (true)
    {
        int.TryParse(Console.ReadLine(), out int userPosI);
        int.TryParse(Console.ReadLine(), out int userPosJ);

        if ((userPosI >= 0 && userPosI < sizeI) && (userPosJ >= 0 && userPosJ < sizeJ))
        {
            if (pole[userPosI, userPosJ] == empty_symbol)
            {
                pole[userPosI, userPosJ] = user_symbol;
                break;
            }
        }

        int value_of_end = 0;

        for (int i = 0; i < sizeI; i++)
        {
            for (int j = 0; j < sizeJ; j++)
            {
                if (pole[i, j] != empty_symbol)
                {
                    value_of_end++;
                }
            }
        }

        if (value_of_end >= sizeI * sizeJ)
        {
            break;
        }

        value_of_end = 0;

    }
}

void Bot(string[,] pole, int sizeI, int sizeJ, string empty_symbol, string bot_symbol)
{
    while (true)
    {
        int randBotI = random.Next(0, sizeI);
        int randBotJ = random.Next(0, sizeJ);

        if (pole[randBotI, randBotJ] == empty_symbol)
        {
            pole[randBotI, randBotJ] = bot_symbol;
            break;
        }

        int value_of_end = 0;

        for (int i = 0; i < sizeI; i++)
        {
            for (int j = 0; j < sizeJ; j++)
            {
                if (pole[i, j] != empty_symbol)
                {
                    value_of_end++;
                }
            }
        }

        if (value_of_end >= sizeI * sizeJ)
        {
            break;
        }

        value_of_end = 0;
    }
}

bool Win(string[,] pole, int sizeI, int sizeJ, string user_symbol, string bot_symbol)
{
    int UsSym = 0;
    //////////// 'Causes of User's win
    ///Перевірка Рядків
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[i, j] == user_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Player Win!");
                return true;
            }
        }
        UsSym = 0;
    }

    ///Перевірка Стовпців
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[j, i] == user_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeJ)
            {
                Console.WriteLine("Player Win!");
                return true;
            }
        }
        UsSym = 0;
    }

    ///Перевірка діагоналей
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[i, j] == user_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Player Win!");
                return true;
            }

            i++;
        }
        UsSym = 0;
    }


    for (int i = 0; i < sizeI; i++)
    {
        for (int j = sizeJ - 1; j >= 0; j--)
        {
            if (pole[i, j] == user_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Player Win!");
                return true;
            }

            i++;
        }
        UsSym = 0;
    }
    //////////// 'Causes of User's win


    //////////// 'Causes of Bot's win
    ///Перевірка Рядків
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[i, j] == bot_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Bot Win!");
                return true;
            }
        }
        UsSym = 0;
    }

    ///Перевірка Стовпців
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[j, i] == bot_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeJ)
            {
                Console.WriteLine("Bot Win!");
                return true;
            }
        }
        UsSym = 0;
    }

    ///Перевірка діагоналей
    for (int i = 0; i < sizeI; i++)
    {
        for (int j = 0; j < sizeJ; j++)
        {
            if (pole[i, j] == bot_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Bot Win!");
                return true;
            }

            i++;
        }
        UsSym = 0;
    }


    for (int i = 0; i < sizeI; i++)
    {
        for (int j = sizeJ - 1; j >= 0; j--)
        {
            if (pole[i, j] == bot_symbol)
            {
                UsSym += 1;
            }

            if (UsSym == sizeI)
            {
                Console.WriteLine("Bot Win!");
                return true;
            }

            i++;
        }
        UsSym = 0;
    }
    //////////// 'Causes of Bot's win

    return false;
}

void Game()
{
    int sizeI = 3;
    int sizeJ = 3;

    string[,] pole = new string[sizeI, sizeJ];

    string empty_symbol = "[_]";
    string user_symbol = "[X]";
    string bot_symbol = "[0]";

    int reason_of_draw = 0;

    FillPole(pole, sizeI, sizeJ, empty_symbol);

    while (true)
    {
        ShowPole(pole);
        if (Win(pole, sizeI, sizeJ, user_symbol, bot_symbol) == false)
        {

            if (reason_of_draw >= sizeI * sizeJ)
            {
                Console.WriteLine("Draw");
                break;
            }

            User(pole, sizeI, sizeJ, empty_symbol, user_symbol);
            Bot(pole, sizeI, sizeJ, empty_symbol, bot_symbol);

            reason_of_draw += 2;

        }
        else
        {
            break;
        }
    }
}

Game();