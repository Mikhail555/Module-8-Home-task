using System;
using System.Collections.Generic;

namespace DesignPatterns
{

    // декоратор


    public interface IBeverage
    {
        string GetDescription();
        double GetCost();
    }

    // Конкретные напитки 

    public class Espresso : IBeverage
    {
        public string GetDescription() => "Эспрессо";
        public double GetCost() => 500;
    }

    public class Tea : IBeverage
    {
        public string GetDescription() => "Чай";
        public double GetCost() => 300;
    }

    public class Latte : IBeverage
    {
        public string GetDescription() => "Латте";
        public double GetCost() => 600;
    }

    public class Mocha : IBeverage
    {
        public string GetDescription() => "Мокка";
        public double GetCost() => 650;
    }

    // Абстракт декор

    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage beverage;

        public BeverageDecorator(IBeverage beverage)
        {
            this.beverage = beverage;
        }

        public virtual string GetDescription() => beverage.GetDescription();
        public virtual double GetCost() => beverage.GetCost();
    }

    // Конкретные декораторы

    public class Milk : BeverageDecorator
    {
        public Milk(IBeverage beverage) : base(beverage) { }

        public override string GetDescription() => beverage.GetDescription() + ", Молоко";
        public override double GetCost() => beverage.GetCost() + 100;
    }

    public class Sugar : BeverageDecorator
    {
        public Sugar(IBeverage beverage) : base(beverage) { }

        public override string GetDescription() => beverage.GetDescription() + ", Сахар";
        public override double GetCost() => beverage.GetCost() + 50;
    }

    public class WhippedCream : BeverageDecorator
    {
        public WhippedCream(IBeverage beverage) : base(beverage) { }

        public override string GetDescription() => beverage.GetDescription() + ", Взбитые сливки";
        public override double GetCost() => beverage.GetCost() + 150;
    }

    public class Caramel : BeverageDecorator
    {
        public Caramel(IBeverage beverage) : base(beverage) { }

        public override string GetDescription() => beverage.GetDescription() + ", Карамель";
        public override double GetCost() => beverage.GetCost() + 120;
    }


    // Адаптер


    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }

    // PayPal
    public class PayPalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"[PayPal] Оплата {amount}₸ успешно проведена через PayPal.");
        }
    }

    public class StripePaymentService
    {
        public void MakeTransaction(double totalAmount)
        {
            Console.WriteLine($"[Stripe] Транзакция на {totalAmount}₸ успешно выполнена через Stripe.");
        }
    }

    // Адаптер для Stripe 
    public class StripePaymentAdapter : IPaymentProcessor
    {
        private readonly StripePaymentService _stripeService;

        public StripePaymentAdapter(StripePaymentService stripeService)
        {
            _stripeService = stripeService;
        }

        public void ProcessPayment(double amount)
        {
            _stripeService.MakeTransaction(amount);
        }
    }

    public class QiwiPaymentService
    {
        public void SendPayment(double sum)
        {
            Console.WriteLine($"[Qiwi] Платёж на {sum}₸ успешно отправлен через QIWI.");
        }
    }

    // Адаптер для киви
    public class QiwiPaymentAdapter : IPaymentProcessor
    {
        private readonly QiwiPaymentService _qiwiService;

        public QiwiPaymentAdapter(QiwiPaymentService qiwiService)
        {
            _qiwiService = qiwiService;
        }

        public void ProcessPayment(double amount)
        {
            _qiwiService.SendPayment(amount);
        }
    }

    
    // Клиент код
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("ПАТТЕРН ДЕКОРАТОР");
            IBeverage beverage = new Espresso();
            beverage = new Milk(beverage);
            beverage = new Sugar(beverage);
            beverage = new WhippedCream(beverage);

            Console.WriteLine($"Ваш напиток: {beverage.GetDescription()}");
            Console.WriteLine($"Итоговая стоимость: {beverage.GetCost()}₸\n");

            IBeverage tea = new Tea();
            tea = new Caramel(tea);
            tea = new Milk(tea);
            Console.WriteLine($"Ваш напиток: {tea.GetDescription()}");
            Console.WriteLine($"Итоговая стоимость: {tea.GetCost()}₸\n");

            Console.WriteLine("ПАТТЕРН АДАПТЕР");

            List<IPaymentProcessor> paymentProcessors = new List<IPaymentProcessor>
            {
                new PayPalPaymentProcessor(),
                new StripePaymentAdapter(new StripePaymentService()),
                new QiwiPaymentAdapter(new QiwiPaymentService())
            };

            foreach (var processor in paymentProcessors)
            {
                processor.ProcessPayment(beverage.GetCost());
            }

            Console.WriteLine("\n✅ Все платежи успешно обработаны!");
        }
    }
}


// Вывод

// декоратор позволяет гибко добавлять новые добавки по типу сахара и тд к напиткам без изменения кода

// а адаптер обеспечивает совместимость разных интерфейсов Пэй пала стрипа киви в одной системе 

// также можем и добавить ещё новые способы оплаты без изменения платежей которые уже есть