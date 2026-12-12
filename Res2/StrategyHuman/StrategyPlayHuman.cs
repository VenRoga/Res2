using Res2ContractsLib.Dtos.Decisions;
using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Rules;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Res2ConsoleApp
{
    /// <summary>
    /// Консольный интерфейс для игрока-человека (выбор действий из предложенных опций).
    /// </summary>
    public class StrategyPlayHuman : IPlayerStrategy
    {
        private const decimal MaxPricePerM2 = 1_000_000_000m;
        private const int MaxObjectsPerKind = 5;

        public string Name => "Игрок";
        public string Description => "Ручное управление через консольное меню";

        public Res Res(IPlayer player, IGameContext context)
        {
            var investments = new List<InvestRes>();
            var listings = new List<ListRes>();
            var ads = new List<AdDecisions>();

            while (true)
            {
                decimal plannedSpending = CalculatePlannedSpending(context, investments, listings, ads);
                decimal availableMoney = player.Money - plannedSpending;

                Console.WriteLine($"\n==========================================");
                Console.WriteLine($"Месяц {context.CurrentTime}/{context.TotalTime} | Сезон: {context.Season} | Игрок: {player.Name}");
                Console.WriteLine($"Баланс: {player.Money:N0} у.е. | Свободно: {availableMoney:N0} у.е.");
                Console.WriteLine($"Запланировано за ход: строек = {investments.Sum(x => x.Count)}, лотов на продажу = {listings.Count}, реклам супермаркетов = {ads.Count}");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("1. Посмотреть свои объекты и ситуацию у соперников");
                Console.WriteLine("2. Начать строительство (дом или супермаркет)");
                Console.WriteLine("3. Выставить жилье на продажу (и задать рекламу)");
                Console.WriteLine("4. Дать рекламу действующему супермаркету");
                Console.WriteLine("0. Завершить ход");
                Console.Write("Выберите действие: ");

                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        ShowOverview(player, context);
                        break;
                    case "2":
                        AddInvestmentOption(context, investments, availableMoney);
                        break;
                    case "3":
                        AddListingOption(player, context, listings, availableMoney);
                        break;
                    case "4":
                        AddSupermarketAdOption(player, context, ads, availableMoney);
                        break;
                    case "0":
                        // Финальная проверка: план не должен превышать баланс
                        decimal finalPlanned = CalculatePlannedSpending(context, investments, listings, ads);
                        if (finalPlanned > player.Money)
                        {
                            Console.WriteLine($"[!] План превышает баланс: {finalPlanned:N0} > {player.Money:N0}. Скорректируйте план.");
                            break;
                        }
                        return new Res(investments, listings, ads);
                    default:
                        Console.WriteLine("Неизвестная команда. Введите цифру от 0 до 4.");
                        break;
                }
            }
        }

        private static decimal CalculatePlannedSpending(
            IGameContext context,
            List<InvestRes> investments,
            List<ListRes> listings,
            List<AdDecisions> ads)
        {
            decimal total = 0m;
            foreach (var inv in investments)
                total += context.Build[inv.Kind].Price * inv.Count;
            foreach (var list in listings)
                total += list.Advertising;
            foreach (var ad in ads)
                total += ad.Advertising;
            return total;
        }

        private static void ShowOverview(IPlayer player, IGameContext context)
        {
            Console.WriteLine("\n[Ваши объекты]");
            if (player.View.Count == 0)
            {
                Console.WriteLine("  Нет объектов.");
            }
            else
            {
                foreach (var v in player.View)
                {
                    string status = v.IsCompleted(context.CurrentTime)
                        ? "ГОТОВ"
                        : $"СТРОИТСЯ (окончание: {v.End} мес., вложено: {v.Price:N0})";
                    string housingInfo = v.Build.Kind == BuildingKindEnum.Supermarket
                        ? $"прибыль/мес: {v.Build.Prib:N0}"
                        : $"непродано: {v.UnSoldSquare:N0} из {v.Square:N0} кв.м. (себест.: {(v.Square > 0 ? v.Build.Price / v.Square : 0):N0}/м2)";
                    Console.WriteLine($"  #{v.Id} {v.Build.Name} [{v.Build.Kind}] — {status}, {housingInfo}");
                }
            }

            Console.WriteLine("\n[Другие игроки]");
            foreach (var other in context.Players.Where(p => p.Id != player.Id))
            {
                int inBuild = other.View.Count(v => !v.IsCompleted(context.CurrentTime));
                int done = other.View.Count(v => v.IsCompleted(context.CurrentTime));
                decimal sold = other.Contract?.Sum(c => c.Square) ?? 0m;
                Console.WriteLine($"  {other.Name}: строится = {inBuild}, готово = {done}, продано жилья = {sold:N0} кв.м.");
            }
        }

        private static void AddInvestmentOption(IGameContext context, List<InvestRes> investments, decimal availableMoney)
        {
            var kinds = context.Build.Keys.OrderBy(k => (int)k).ToList();

            Console.WriteLine("\n[Доступные объекты для строительства]");
            for (int i = 0; i < kinds.Count; i++)
            {
                var b = context.Build[kinds[i]];
                decimal monthly = b.Time > 0 ? b.Price / b.Time : b.Price;
                string extra = b.Kind == BuildingKindEnum.Supermarket
                    ? $"базовая прибыль: {b.Prib:N0}/мес."
                    : $"площадь: {b.Square:N0} кв.м., базовый спрос: {b.Spros:N0} кв.м.";
                Console.WriteLine($"  {i + 1}. {b.Name} — стоимость: {b.Price:N0} ({monthly:N0}/мес.), срок: {b.Time} мес., {extra}");
            }
            Console.WriteLine("  0. Назад");

            int idx = ReadInt("Выберите тип объекта: ", 0, kinds.Count);
            if (idx == 0) return;

            var selectedKind = kinds[idx - 1];
            decimal price = context.Build[selectedKind].Price;

            // Уже запланированные объекты этого типа
            var existing = investments.FirstOrDefault(x => x.Kind == selectedKind);
            int already = existing?.Count ?? 0;

            if (already >= MaxObjectsPerKind)
            {
                Console.WriteLine($"[!] За ход можно запланировать не более {MaxObjectsPerKind} объектов этого типа.");
                return;
            }

            int maxAdd = MaxObjectsPerKind - already;
            int count = ReadInt($"Количество объектов (1..{maxAdd}): ", 1, maxAdd);

            int newCount = already + count;
            decimal totalCost = price * newCount;
            decimal alreadyReserved = price * already;
            decimal canSpend = availableMoney + alreadyReserved;

            if (totalCost > canSpend)
            {
                Console.WriteLine($"[!] Недостаточно свободных денег! Требуется: {totalCost:N0}, доступно: {canSpend:N0}.");
                return;
            }

            investments.RemoveAll(x => x.Kind == selectedKind);
            investments.Add(new InvestRes(selectedKind, newCount));
            Console.WriteLine($"Добавлено в план строительства (итого по типу: {newCount} шт.).");
        }

        private static void AddListingOption(IPlayer player, IGameContext context, List<ListRes> listings, decimal availableMoney)
        {
            var availableHouses = player.View
                .Where(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.UnSoldSquare > 0m)
                .ToList();

            if (availableHouses.Count == 0)
            {
                Console.WriteLine("\nУ вас нет домов с непроданной площадью.");
                return;
            }

            Console.WriteLine("\n[Дома с доступной площадью]");
            for (int i = 0; i < availableHouses.Count; i++)
            {
                var h = availableHouses[i];
                decimal costPerM2 = h.Square > 0 ? h.Build.Price / h.Square : 0m;
                string state = h.IsCompleted(context.CurrentTime) ? "готов" : $"строится до {h.End} мес.";
                Console.WriteLine($"  {i + 1}. Дом #{h.Id} ({h.Build.Name}, {state}) — доступно: {h.UnSoldSquare:N0} кв.м., себестоимость: {costPerM2:N0}/м2");
            }
            Console.WriteLine("  0. Назад");

            int idx = ReadInt("Выберите дом: ", 0, availableHouses.Count);
            if (idx == 0) return;

            var selected = availableHouses[idx - 1];
            decimal minSq = selected.UnSoldSquare >= 1m ? 1m : selected.UnSoldSquare;
            decimal square = ReadDecimal($"Сколько кв.м. выставить (макс. {selected.UnSoldSquare:N0}): ", minSq, selected.UnSoldSquare);
            decimal price = ReadDecimal("Цена за 1 кв.м.: ", 1m, MaxPricePerM2);

            decimal selectedCostPerM2 = selected.Build.Price / selected.Square; //показ продажи

            double probability =
                GameRules.CalculateSaleProbability(price, selectedCostPerM2);

            decimal failedPrice =
                selectedCostPerM2 * GameRules.FailedSaleMultiplier;
            Console.WriteLine($"Вероятность успеха: {probability:P2}");
            Console.WriteLine($"Цена при успехе: {price:N2} у.е./м2");
            Console.WriteLine($"Цена при неудаче: {failedPrice:N2} у.е./м2");

            // Учитываем ранее назначенную рекламу на этот же лот
            var oldListing = listings.FirstOrDefault(x => x.ProjectId == selected.Id);
            decimal oldAd = oldListing?.Advertising ?? 0m;
            decimal maxAd = Math.Max(0m, availableMoney + oldAd);

            decimal ad = ReadDecimal(
                $"Затраты на рекламу этого жилья (0 — без рекламы, макс. {maxAd:N0}): ",
                0m,
                maxAd);

            listings.RemoveAll(x => x.ProjectId == selected.Id);
            listings.Add(new ListRes(selected.Id, square, price, ad));
            Console.WriteLine("Заявка на продажу добавлена.");
        }

        private static void AddSupermarketAdOption(IPlayer player, IGameContext context, List<AdDecisions> ads, decimal availableMoney)
        {
            var markets = player.View
                .Where(v => v.Build.Kind == BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime))
                .ToList();

            if (markets.Count == 0)
            {
                Console.WriteLine("\nУ вас пока нет построенных супермаркетов.");
                return;
            }

            Console.WriteLine("\n[Действующие супермаркеты]");
            for (int i = 0; i < markets.Count; i++)
            {
                var sm = markets[i];
                Console.WriteLine($"  {i + 1}. Супермаркет #{sm.Id} ({sm.Build.Name}) — базовая прибыль: {sm.Build.Prib:N0}");
            }
            Console.WriteLine("  0. Назад");

            int idx = ReadInt("Выберите супермаркет: ", 0, markets.Count);
            if (idx == 0) return;

            var selected = markets[idx - 1];

            // Учитываем ранее назначенную рекламу на этот же объект
            var oldAdDecision = ads.FirstOrDefault(x => x.ProjectId == selected.Id);
            decimal oldAd = oldAdDecision?.Advertising ?? 0m;
            decimal maxAd = Math.Max(0m, availableMoney + oldAd);

            decimal ad = ReadDecimal(
                $"Сумма на рекламу товаров (0 — снять рекламу, макс. {maxAd:N0}): ",
                0m,
                maxAd);

            ads.RemoveAll(x => x.ProjectId == selected.Id);
            if (ad > 0m)
            {
                ads.Add(new AdDecisions(selected.Id, ad));
                Console.WriteLine("Реклама супермаркета запланирована.");
            }
            else
            {
                Console.WriteLine(oldAd > 0m
                    ? "Реклама супермаркета снята."
                    : "Реклама не назначена.");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out int val) && val >= min && val <= max)
                    return val;
                Console.WriteLine($"Введите целое число от {min} до {max}.");
            }
        }

        private static decimal ReadDecimal(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(prompt);

                // Убираем пробелы и неразрывные пробелы (разделители тысяч)
                string raw = (Console.ReadLine() ?? "")
                    .Trim()
                    .Replace("\u00A0", "")
                    .Replace(" ", "");

                // Сначала пробуем текущую культуру (например, ru-RU: "1000,5"),
                // затем — инвариантную (например, "1000.5" или "1,000.5").
                bool ok = decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal val);
                if (!ok)
                    ok = decimal.TryParse(raw.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out val);

                if (ok && val >= min && val <= max)
                    return val;

                Console.WriteLine($"Введите число от {min:N0} до {max:N0}.");
            }
        }
    }
}