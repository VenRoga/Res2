using Res2.StrategyBot;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Rules;
using Res2CoreLib.Classes;
using Res2CoreLib.Classes.BaseClasses;

namespace Res2ConsoleApp
{
    internal class Program
    {
        private static void Main()
        {
            int playerCount = ReadIntInRange("Введите количество игроков N (2..5): ", 2, 5, defaultValue: 3);
            int totalMonths = ReadIntInRange("Введите длительность игры в месяцах M (6..24): ", 6, 24, defaultValue: 12);
            decimal initialMoney = 37_000_000m;

            var buildings = new Dictionary<BuildingKindEnum, IBuilding>
            {
                [BuildingKindEnum.PanelHouse] = new BuildingSpec(
                    BuildingKindEnum.PanelHouse, "Панельный дом", 7, 1000m, 8_000_000m, 400m, 0m),
                [BuildingKindEnum.MonolithicHouse] = new BuildingSpec(
                    BuildingKindEnum.MonolithicHouse, "Монолитный дом", 9, 1200m, 12_000_000m, 350m, 0m),
                [BuildingKindEnum.BrickHouse] = new BuildingSpec(
                    BuildingKindEnum.BrickHouse, "Кирпичный дом", 11, 1400m, 16_000_000m, 300m, 0m),
                [BuildingKindEnum.Supermarket] = new BuildingSpec(
                    BuildingKindEnum.Supermarket, "Супермаркет", 5, 500m, 2_500_000m, 0m, 400_000m)
            };

            var rules = new GameRules(
                initialMoney: initialMoney,
                buildings: buildings,
                advertisement: new AdvertisementRules(housBonus: 0.000005m, supermarketBonus: 0.00006m),
                synergy: new SynergyRules(housBoost: 0.05m, supermarketBoost: 0.1m),
                seasonMultipli: new SeasonMultipliRules(
                    housing: new Dictionary<SeasonEnum, decimal>
                    {
                        [SeasonEnum.Winter] = 0.9m,
                        [SeasonEnum.Spring] = 1.0m,
                        [SeasonEnum.Summer] = 1.2m,
                        [SeasonEnum.Autumn] = 1.4m
                    },
                    supermarket: new Dictionary<SeasonEnum, decimal>
                    {
                        [SeasonEnum.Winter] = 1.4m,
                        [SeasonEnum.Spring] = 0.9m,
                        [SeasonEnum.Summer] = 1.0m,
                        [SeasonEnum.Autumn] = 1.2m
                    }
                ),
                delay: new DelayRules(delayVer: 0.1)
            );

            // Фабрики стратегий ботов: создают свежий экземпляр на каждого бота,
            // чтобы избежать общего состояния при циклическом повторении стратегий,
            // когда ботов больше, чем типов стратегий.
            var botStrategyFactories = new Func<IPlayerStrategy>[]
            {
                () => new StrategyPlayEasyBot(),
                () => new StrategyPlayMediumBot(),
                () => new StrategyPlayHardBot()
            };

            var players = new List<BasePlayer>();

            // Первый игрок — человек (выбирает опции в консоли)
            players.Add(new BasePlayer(
                id: 1,
                name: "Игрок 1",
                money: initialMoney,
                strategy: new StrategyPlayHuman()
            ));

            // Остальные (до N) — боты
            for (int i = 1; i < playerCount; i++)
            {
                var factory = botStrategyFactories[(i - 1) % botStrategyFactories.Length];
                var botStrategy = factory();
                players.Add(new BasePlayer(
                    id: i + 1,
                    name: $"Бот {i} ({botStrategy.Name})",
                    money: initialMoney,
                    strategy: botStrategy
                ));
            }

            IResAgency agency = new BaseAgency();
            var game = new BaseGame(players, rules, agency, totalMonths);

            Console.WriteLine("\n=== СТАРТ ИГРЫ ===");
            game.Run();

            var results = game.GetResult();
            Console.WriteLine("\n=== ИТОГИ ИГРЫ ===");
            if (results == null)
            {
                Console.WriteLine("Результаты игры недоступны (GetResult вернул null).");
                return;
            }

            foreach (var r in results)
            {
                Console.WriteLine(
                    $"#{r.Rank} {r.PlayerName} | Итого: {r.ResultMoney:N0} | " +
                    $"Деньги: {r.Money:N0} | Стройки: {r.BuildInProgress:N0} | " +
                    $"Непроданное жилье: {r.UnsoldValue:N0} | Супермаркеты: {r.Bonus:N0}"
                );
            }
        }

        private static int ReadIntInRange(string prompt, int min, int max, int defaultValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input.Trim(), out int value))
            {
                Console.WriteLine($"[!] Некорректный ввод, используется значение по умолчанию: {defaultValue}.");
                return defaultValue;
            }

            if (value < min || value > max)
            {
                Console.WriteLine($"[!] Значение вне диапазона {min}..{max}, используется значение по умолчанию: {defaultValue}.");
                return defaultValue;
            }

            return value;
        }
    }
}