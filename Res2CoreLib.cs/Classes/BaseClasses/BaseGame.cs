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
    /// <summary>
    /// отображет игровое поле 
    /// </summary>
    public class BaseGame : IGameResult
    {
        private readonly List<BasePlayer> _players; 
        private readonly GameRules _rules;
        private readonly IResAgency _agency;
        private readonly Random _random = new Random();
        private int _globalProjectId = 1; //для того что бы постройки одного типа были у каждого игрока свои
        public int CurrentTime { get; private set; } //текущее время
        public int TotalTime { get; } //сколько всего ходов
        public bool IsFinished => CurrentTime > TotalTime;

        public BaseGame(List<BasePlayer> players, GameRules rules, IResAgency agency, int totalMonths)
        {
            if (totalMonths < 6 || totalMonths > 24)
                throw new ArgumentOutOfRangeException(nameof(totalMonths), "Число шагов M должно быть от 6 до 24.");

            _players = players;
            _rules = rules;
            _agency = agency;
            TotalTime = totalMonths;
            CurrentTime = 1;
        }

        public IGameContext GameContext //ткущий месяц, время года и контекст игры для игроков
        {
            get
            {
                SeasonEnum season = (SeasonEnum)(((CurrentTime - 1) / 3) % 4);
                return new GameContext(CurrentTime, TotalTime, season, _players, _rules.Buildings, _rules);
            }
        }

        public void Run()
        {
            while (!IsFinished) RunTime();
        }

        public void RunTime()
        {
            var context = GameContext;
            var season = context.Season;

            Console.WriteLine($"\n=== Месяц {CurrentTime}, Сезон: {season} ===");

            // Шаг 1: бухгалтерия, задержки и сдвиг рекламы
            foreach (var player in _players)
            {
                player.Money += player.PendingIncome;
                player.PendingIncome = 0m;

                foreach (var project in player.Projects)
                {
                    if (!project.IsCompleted(CurrentTime))
                    {
                        if (_random.NextDouble() < _rules.Delay.DelayVer)
                            project.ApplyDelay(1);

                        if (player.Money >= project.MonthlySpend)
                        {
                            player.Money -= project.MonthlySpend;
                            project.InvestInConstruction();
                        }
                        else
                        {
                            Console.WriteLine($"[!] {player.Name} не хватает денег на платеж по проекту #{project.Id}.");
                        }
                    }

                    project.AdMoneyForAgencyLast = project.AdMoneyForAgencyCurr;
                    project.AdMoneyForAgencyCurr = 0m;
                }
            }

            // Шаг 2: сбор решений игроков
            var allOffers = new List<PlayerOfferDto>();

            foreach (var player in _players)
            {
                var decision = player.Strategy.Res(player, context);

                foreach (var inv in decision.Investment)
                {
                    var spec = _rules.Buildings[inv.Kind];
                    decimal monthlyCost = (spec.Time > 0 ? spec.Price / spec.Time : spec.Price) * inv.Count;

                    if (player.Money >= monthlyCost)
                    {
                        for (int i = 0; i < inv.Count; i++)
                            player.AddProject(new Project(_globalProjectId++, player.Id, spec, CurrentTime));
                    }
                    else
                    {
                        Console.WriteLine($"[!] {player.Name} не хватает денег на старт постройки.");
                    }
                }

                foreach (var listItem in decision.List)
                {
                    var project = player.Projects.FirstOrDefault(p => p.Id == listItem.ProjectId);
                    if (project == null || project.UnSoldSquare < listItem.Square)
                        continue;

                    decimal appliedAd = 0m;
                    if (listItem.Advertising > 0m && player.Money >= listItem.Advertising)
                    {
                        player.Money -= listItem.Advertising;
                        project.AdMoneyForAgencyCurr += listItem.Advertising;
                        appliedAd = listItem.Advertising;
                    }

                    allOffers.Add(new PlayerOfferDto(
                        player.Id,
                        project.Id,
                        project.Build.Kind,
                        listItem.Square,
                        listItem.Price,
                        appliedAd,
                        project.AdMoneyForAgencyLast));
                }

                foreach (var ad in decision.Ad)
                {
                    var project = player.Projects.FirstOrDefault(p => p.Id == ad.ProjectId && p.IsCompleted(CurrentTime));
                    if (project != null && ad.Advertising > 0m && player.Money >= ad.Advertising)
                    {
                        player.Money -= ad.Advertising;
                        project.AdMoneyForAgencyCurr += ad.Advertising;
                    }
                }
            }

            // Шаг 3: распределение спроса агентством
            var completedMarketsByPlayer = _players.ToDictionary(
                p => p.Id,
                p => p.Projects.Where(x => x.Build.Kind == BuildingKindEnum.Supermarket && x.IsCompleted(CurrentTime)).ToList());

            var agencyResponse = _agency.Distribute(new AgencyRequestDto(
                allOffers,
                season,
                _rules.Buildings,
                completedMarketsByPlayer.ToDictionary(x => x.Key, x => x.Value.Count),
                _rules));

            foreach (var sale in agencyResponse.Sales)
            {
                var player = _players.First(p => p.Id == sale.PlayerId);
                var project = player.Projects.First(x => x.Id == sale.ProjectId);

                project.SoldSquare += sale.Square;
                player.PendingIncome += sale.Plus;
                player.AddPastSale(new PastSale(player.PastSales.Count + 1, CurrentTime, project.Build.Kind, sale.Square, sale.Price));
            }

            // Шаг 4: прибыль супермаркетов
            decimal seasonMult = _rules.SeasonMultipli.Supermarket[season];
            foreach (var player in _players)
            {
                int completedHouses = player.Projects.Count(x =>
                    x.Build.Kind != BuildingKindEnum.Supermarket && x.IsCompleted(CurrentTime));

                decimal synergyMult = 1.0m + (completedHouses * _rules.Synergy.SupermarketBoost);

                foreach (var sm in completedMarketsByPlayer[player.Id])
                {
                    decimal adMult =
                        _rules.CalculateSupermarketAdMultiplier(sm.AdMoneyForAgencyCurr);
                    player.PendingIncome += sm.Build.Prib * seasonMult * adMult * synergyMult;
                }
            }

            CurrentTime++;
        }

        public IReadOnlyList<Result> GetResult()
        {
            var sorted = _players
                .Select(CalculatePlayerResult)
                .OrderByDescending(r => r.ResultMoney)
                .ToList();

            for (int i = 0; i < sorted.Count; i++)
                sorted[i].Rank = i + 1;

            return sorted;
        }

        private Result CalculatePlayerResult(BasePlayer player)
        {
            decimal cash = player.Money + player.PendingIncome;
            decimal inProgress = player.Projects.Where(p => !p.IsCompleted(CurrentTime)).Sum(p => p.Price);
            decimal unsoldValue = player.Projects
                .Where(p => p.Build.Kind != BuildingKindEnum.Supermarket && p.IsCompleted(CurrentTime))
                .Sum(p => p.UnSoldSquare * p.CostPerSquareMeter);
            decimal superValue = player.Projects
                .Where(p => p.Build.Kind == BuildingKindEnum.Supermarket && p.IsCompleted(CurrentTime))
                .Sum(p => p.Price * 1.6m);

            decimal total = cash + inProgress + unsoldValue + superValue;

            return new Result(
                player.Id,
                player.Name,
                cash,
                superValue,
                unsoldValue,
                inProgress,
                total,
                player.Projects.Cast<IView>().ToList());
        }
    }
}