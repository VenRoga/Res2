using Res2ContractsLib;
using Res2ContractsLib.Dtos;
using Res2ContractsLib.Dtos.Agency;
using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;
using Res2ContractsLib.Rules;
using Res2CoreLib.BaseClasses.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Res2CoreLib.Classes.BaseClasses
{
    //очень перепроверить
    /// <summary>
    /// 
    /// </summary>
    public class BaseGame : IGameResult
    {
        private readonly List<BasePlayer> _players;
        private readonly GameRules _rules;
        private readonly IResAgency _agency;
        private readonly Random _random = new Random();
        private int _globalProjectId = 1; 
        public int CurrentTime { get; private set; }
        public int TotalTime { get; }
        public bool IsFinished => CurrentTime > TotalTime;

        public BaseGame(List<BasePlayer> players, GameRules rules, IResAgency agency, int totalMonths)
        {
            if (players.Count < 2 || players.Count > 5)
                throw new ArgumentOutOfRangeException(nameof(players), "Число игроков N должно быть от 2 до 5.");

            if (totalMonths < 6 || totalMonths > 24)
                throw new ArgumentOutOfRangeException(nameof(totalMonths), "Число шагов M должно быть от 6 до 24.");

            _players = players;
            _rules = rules;
            _agency = agency;
            TotalTime = totalMonths;
            CurrentTime = 1;
        }

        public IGameContext GameContext
        {
            get
            {
                SeasonEnum season = (SeasonEnum)(((CurrentTime - 1) / 3) % 4);
                return new GameContext(CurrentTime, TotalTime, season, _players, _rules.Buildings, _rules);
            }
        }

        public void Run()
        {
            while (!IsFinished)
            {
                RunTime();
            }
        }

        public void RunTime()
        {
            Console.WriteLine($"\n=== Месяц {CurrentTime}, Сезон: {GameContext.Season} ===");

            // ШАГ 1: БУХГАЛТЕРИЯ И ЗАДЕРЖКИ (Начало месяца)
            foreach (var player in _players)
            {
                // 1. Начисляем отложенный доход (за прошлый месяц)
                player.Money += player.PendingIncome;
                player.PendingIncome = 0m;

                // 2. Списываем деньги за стройку, проверяем задержки и сдвигаем рекламу
                foreach (var project in player.Projects)
                {
                    if (!project.IsCompleted(CurrentTime))
                    {
                        if (_random.NextDouble() < _rules.Delay.DelayVer)
                        {
                            project.ApplyDelay(1);
                        }

                        if (player.Money >= project.MonthlySpend)
                        {
                            player.Money -= project.MonthlySpend;
                            project.InvestInConstruction();
                        }
                        else
                        {
                            Console.WriteLine($"[!] {player.Name} не хватает денег на ежемесячный платеж по проекту #{project.Id}!");
                        }
                    }

                    // Реклама текущего месяца становится прошлой
                    project.AdMoneyForAgencyLast = project.AdMoneyForAgencyCurr;
                    project.AdMoneyForAgencyCurr = 0m;
                }
            }

            // ШАГ 2: СБОР РЕШЕНИЙ
            var allOffers = new List<PlayerOfferDto>();
            var context = GameContext;

            foreach (var player in _players)
            {
                var decision = player.Strategy.Decide(player, context);

                // 2.1 Обработка инвестиций (строительство)
                foreach (var inv in decision.Investment)
                {
                    var spec = _rules.Buildings[inv.Kind];
                    decimal totalCost = spec.Price * inv.Count;

                    if (player.Money >= totalCost) // ПРОВЕРКА
                    {
                        player.Money -= totalCost; // СПИСАНИЕ
                        for (int i = 0; i < inv.Count; i++)
                        {
                            var newProject = new Project(
                            id: _globalProjectId++,
                            ownerId: player.Id,
                            build: spec,
                            startMonth: CurrentTime
                        );
                        player.AddProject(newProject);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[!] {player.Name} не хватает денег на постройку!");
                    }
                }

                // 2.2 Обработка выставления жилья на продажу
                foreach (var listItem in decision.List)
                {
                    var project = player.Projects.FirstOrDefault(p => p.Id == listItem.ProjectId);
                    if (project != null && project.UnSoldSquare >= listItem.Square)
                    {
                        if (player.Money >= listItem.Advertising)
                        {
                            player.Money -= listItem.Advertising;
                            project.AdMoneyForAgencyCurr = listItem.Advertising;
                        }

                        allOffers.Add(new PlayerOfferDto(
                            playerId: player.Id,
                            projectId: project.Id,
                            kind: project.Build.Kind,
                            squre: listItem.Square,
                            prive: listItem.Price,
                            advertsPrice: project.AdMoneyForAgencyCurr,
                            lastAdvertPrice: project.AdMoneyForAgencyLast
                        ));
                    }
                }

                // 2.3 Обработка рекламы супермаркетов
                foreach (var ad in decision.Ad)
                {
                    var project = player.Projects.FirstOrDefault(p => p.Id == ad.ProjectId && p.IsCompleted(CurrentTime));
                    if (project != null && player.Money >= ad.Advertising)
                    {
                        player.Money -= ad.Advertising;
                        project.AdMoneyForAgencyCurr = ad.Advertising;
                    }
                }
            }

            // ШАГ 3: РАБОТА АГЕНТСТВА (Рынок жилья)
            var supermarketCounts = _players.ToDictionary(
                p => p.Id,
                p => p.Projects.Count(x => x.Build.Kind == BuildingKindEnum.Supermarket && x.IsCompleted(CurrentTime))
            );

            var agencyRequest = new AgencyRequestDto(
                offers: allOffers,
                season: GameContext.Season,
                build: _rules.Buildings,
                supermarketPlayer: supermarketCounts,
                rules: _rules
            );

            var agencyResponse = _agency.Distribute(agencyRequest);

            foreach (var sale in agencyResponse.Sales)
            {
                var player = _players.First(p => p.Id == sale.PlayerId);
                var project = player.Projects.First(x => x.Id == sale.ProjectId);

                project.SoldSquare += sale.Square;
                player.PendingIncome += sale.Plus;

                player.AddPastSale(new PastSale(
                    id: player.PastSales.Count + 1,
                    date: CurrentTime,
                    kind: project.Build.Kind,
                    square: sale.Square,
                    price: sale.Price
                ));
            }

            // ШАГ 4: РАБОТА СУПЕРМАРКЕТОВ (Прибыль)
            var currentSeason = GameContext.Season;
            foreach (var player in _players)
            {
                var completedHouses = player.Projects.Count(x =>
                    x.Build.Kind != BuildingKindEnum.Supermarket && x.IsCompleted(CurrentTime));

                foreach (var sm in player.Projects.Where(x => x.Build.Kind == BuildingKindEnum.Supermarket && x.IsCompleted(CurrentTime)))
                {
                    decimal baseProfit = sm.Build.Prib;
                    decimal seasonMult = _rules.SeasonMultipli.Supermarket[currentSeason];
                    decimal adMult = 1.0m + (sm.AdMoneyForAgencyCurr * _rules.Advertisement.SupermarketBonus);
                    decimal synergyMult = 1.0m + (completedHouses * _rules.Synergy.SupermarketBoost);

                    decimal profit = baseProfit * seasonMult * adMult * synergyMult;
                    player.PendingIncome += profit;
                }
            }

            // ШАГ 5: КОНЕЦ МЕСЯЦА
            CurrentTime++;
        }

        public IReadOnlyList<Result> GetResult()
        {
            var results = new List<Result>();

            foreach (var player in _players)
            {
                decimal cash = player.Money + player.PendingIncome;

                decimal inProgress = player.Projects
                    .Where(p => !p.IsCompleted(CurrentTime))
                    .Sum(p => p.Price);

                decimal unsoldValue = player.Projects
                    .Where(p => p.Build.Kind != BuildingKindEnum.Supermarket && p.IsCompleted(CurrentTime))
                    .Sum(p => p.UnSoldSquare * p.CostPerSquareMeter);

                decimal superValue = player.Projects
                    .Where(p => p.Build.Kind == BuildingKindEnum.Supermarket && p.IsCompleted(CurrentTime))
                    .Sum(p => p.Price * 1.6m);

                decimal total = cash + inProgress + unsoldValue + superValue;

                results.Add(new Result(
                    playerId: player.Id,
                    playerName: player.Name,
                    money: cash,
                    bonus: superValue,
                    unsoldSquare: unsoldValue,
                    buildInProgress: inProgress,
                    resultMoney: total,
                    build: player.Projects.Cast<IView>().ToList()
                ));
            }

            var sorted = results.OrderByDescending(r => r.ResultMoney).ToList();
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].Rank = i + 1;
            }

            return sorted;
        }
    }
}