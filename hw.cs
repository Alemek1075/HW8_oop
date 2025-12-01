//1//
using System;
using System.Runtime.ConstrainedExecution;

namespace AbstractFactory
{
    class Mercedes : Car
    {
        public override void Info()
        {
            Console.WriteLine("Mercedes");
        }
    }

    class MercedesEngine : Engine
    {
        public override void GetPower()
        {
            Console.WriteLine("Mercedes Engine 5.0");
        }
    }

    class MercedesFactory : ICarFactory
    {
        Car ICarFactory.CreateCar()
        {
            return new Mercedes();
        }

        Engine ICarFactory.CreateEngine()
        {
            return new MercedesEngine();
        }
    }
}

//2//

using System;

namespace Builder
{
    class MargaritaPizzaBuilder : PizzaBuilder
    {
        public override void BuildDough() { pizza.SetDough("thin"); }
        public override void BuildSauce() { pizza.SetSauce("tomato"); }
        public override void BuildTopping() { pizza.SetTopping("mozzarella+basil"); }
    }
}

//3//
using System;

namespace Mediator.Examples
{
    class ConcreteColleague3 : Colleague
    {
        public ConcreteColleague3(Mediator mediator) : base(mediator)
        {
        }

        public void Send(string message)
        {
            mediator.Send(message, this);
        }

        public void Notify(string message)
        {
            Console.WriteLine("Colleague3 gets message: " + message);
        }
    }
}

//4//
using System;

namespace Decorator.Tree
{
    public abstract class Tree
    {
        public abstract void LightUp();
    }

    public class ChristmasTree : Tree
    {
        public override void LightUp()
        {
            Console.WriteLine("Ялинка стоїть.");
        }
    }

    public abstract class TreeDecorator : Tree
    {
        protected Tree _tree;

        public TreeDecorator(Tree tree)
        {
            _tree = tree;
        }

        public override void LightUp()
        {
            if (_tree != null)
            {
                _tree.LightUp();
            }
        }
    }

    public class Garland : TreeDecorator
    {
        public Garland(Tree tree) : base(tree) { }

        public override void LightUp()
        {
            base.LightUp();
            Console.WriteLine("Гірлянда світиться!");
        }
    }

    public class Ornaments : TreeDecorator
    {
        public Ornaments(Tree tree) : base(tree) { }

        public override void LightUp()
        {
            base.LightUp();
            Console.WriteLine("Прикраси виблискують!");
        }
    }
}

//5//
using System;

namespace PrototypeFigure
{
    class Triangle : IFigure
    {
        int sideA;
        int sideB;
        int sideC;

        public Triangle(int a, int b, int c)
        {
            sideA = a;
            sideB = b;
            sideC = c;
        }

        public IFigure Clone()
        {
            return new Triangle(this.sideA, this.sideB, this.sideC);
        }

        public void GetInfo()
        {
            Console.WriteLine("Трикутник зі сторонами {0}, {1}, {2}", sideA, sideB, sideC);
        }
    }
}

//6//
using System;

namespace Patterns
{
    public interface ITarget
    {
        string GetRequest();
    }

    public class Adaptee
    {
        public string GetSpecificRequest()
        {
            return "Specific request";
        }
    }

    public class Adapter : ITarget
    {
        private readonly Adaptee _adaptee;

        public Adapter(Adaptee adaptee)
        {
            _adaptee = adaptee;
        }

        public string GetRequest()
        {
            return $"This is '{_adaptee.GetSpecificRequest()}'";
        }
    }

    public abstract class Creator
    {
        public abstract IProduct FactoryMethod();
    }

    public class ConcreteCreatorA : Creator
    {
        public override IProduct FactoryMethod()
        {
            return new ConcreteProductA();
        }
    }

    public interface IProduct
    {
        string Operation();
    }

    public class ConcreteProductA : IProduct
    {
        public string Operation()
        {
            return "{Result of ConcreteProductA}";
        }
    }
}

