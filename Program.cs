using static System.Console;

namespace One
{
    class Program
    {
        static void Main()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "placeOfShame.txt");
            List<PlayProf> players = new List<PlayProf>();
            if (!File.Exists(path))
            {
                using (File.Create(path)) { }
            }

            List<string> data = [.. File.ReadAllLines(path)];

            string name; 
            int maxLvl; 
            int score;

            for (int i = 0; i < data.Count; i += 4)
            {
                name = data[i].Split(": ")[1];
                maxLvl = int.Parse(data[i + 1].Split(": ")[1]);
                score = int.Parse(data[i + 2].Split(": ")[1]);
                players.Add(new PlayProf(name, maxLvl, score));
            }
                
            WriteLine("Введите имя игрока:");
            string enterName = ReadLine()!;
            PlayProf actulPlayer = null!;
            foreach (PlayProf player in players)
            {
                if (player.playerName == enterName)
                {
                    actulPlayer = player;
                }
            }
            if (actulPlayer == null)
            {
                actulPlayer = new PlayProf(enterName, 1, 0);
                players.Add(actulPlayer);
            }

            Game(actulPlayer, players, path);        
            SaveGame(players, path);
        }

        static int GetInt(string msg = null!)
        {
            WriteLine(msg);
            while (true)
            {
                string input = ReadLine()!;
                if (int.TryParse(input, out int put)) 
                    return put; 
                else 
                    WriteLine("Неверно написал, дружище. Попробуй ещё разок, не сдавайся)");
            }    
        }

        static void SaveGame(List<PlayProf> players, string path)
        {
            string playerData = "";
            foreach (PlayProf player in players)
            {
                playerData += $"PlayerName: {player.playerName}\nmaxlvl: {player.maxlvl}\nScore: {player.score}\n---\n";
            }
            File.WriteAllText(path, playerData);
        }

        static void Game(PlayProf actulPlayer, List<PlayProf> players, string path)
        {
            string pathBoard = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shameboard.txt");

            int lvl = 1;
            if (actulPlayer.maxlvl == lvl)
                WriteLine("\nВаш уровень: 1");
            else
                while (true)
                {   
                    lvl = GetInt($"Выберите уровень от 1 до {actulPlayer.maxlvl}.");
                    if (lvl > actulPlayer.maxlvl || lvl <= 0)
                        WriteLine("Введённый уровень недоступен.");
                    else
                        break;
                }

            int maxInt = 0;
            switch (lvl)
            {
                case 1:
                    maxInt = 10;
                    break;
                case 2:
                    maxInt = 50;
                    break;
                case 3:
                    maxInt = 100;
                    break;
                case 4:
                    maxInt = 250;
                    break;
                case 5:
                    maxInt = 1000;
                    break;
            }

            Random random = new Random();
            int nud = random.Next(1, maxInt);
            WriteLine($"Угадай число от 1 до {maxInt}.");
            
            int prosh = 0;
            byte vira = 1;
            while (true)
            {
                int pop = GetInt();
                if (pop == nud)
                    break;
                else if (pop == prosh)
                    WriteLine("Да неправильное это число, другое давай!");
                else if (pop < 1 || pop > maxInt)
                    WriteLine("Ты чё, особо одрённый? Границы загаданного числа видишь, нет?");
                else if (pop > nud)
                    if (vira == 0 && prosh < pop)
                        WriteLine("Ну не тупи ты! Говорю взять ниже, значит, назови число меньше!");
                    else
                    {
                        vira = 0; 
                        WriteLine("Бери ниже.");
                    }    
                else 
                    if (vira == 2 && prosh > pop)
                        WriteLine("Ну не тупи ты! Говорю взять выше, значит, назови число больше!");
                    else
                        {
                            vira = 2; 
                            WriteLine("Бери выше.");
                        }  
                prosh = pop;
            } 
            WriteLine("Верно!");

            actulPlayer.Addscore(lvl*lvl*10);
            if (lvl == actulPlayer.maxlvl && lvl < 5)
                actulPlayer.Addlvl();

            WriteLine($"\nУровень {lvl} пройден! Текущие данные: \nИгрок {actulPlayer.playerName}\nМакс. уровень {actulPlayer.maxlvl}\nСчёт {actulPlayer.score}");
            SaveGame(players, path);
            
            int choise;
            while (true)
            {
                choise = GetInt("\nВыбрать уровень (1) / Выйти (2)");
                if (choise == 1 || choise == 2)
                    break;
            }
            WriteLine("\nПринято. Нажмите любую клавишу, чтобы продолжить.");
            ReadKey();
            Clear();
            if (choise == 1)
                Game(actulPlayer, players, path);
            else if (choise == 2)
            {
                ShameBoardSave(players, pathBoard); 
                ShameBoardShow(pathBoard);
            }
        }

        static void ShameBoardSave(List<PlayProf> players, string pathBoard)
        {
            if (!File.Exists(pathBoard))
            {
                using (File.Create(pathBoard)) { } 
            }

            players.Sort((plr1, plr2) => plr2.score.CompareTo(plr1.score));
            
            string data = "";
            foreach (PlayProf player in players)
            {
                data += $"PlayerName: {player.playerName}, Level: {player.maxlvl}, Score: {player.score}\n----------\n";
            }

            File.WriteAllText(pathBoard, data);
        }

        static void ShameBoardShow(string pathBoard)
        {
            string[] lines = File.ReadAllLines(pathBoard);

            WriteLine("Игрок | Уровень | Счёт");

            for (int i = 0; i < lines.Length; i+= 2) 
            {
                string[] linee = lines[i].Split(", ");
                string name = linee[0].Split(": ")[1];
                string level = linee[1].Split(": ")[1];
                string score = linee[2].Split(": ")[1];
                WriteLine($"{name} | {level} | {score}");
            }
        }
    }
}
