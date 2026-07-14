namespace _13._07._2026
{
    internal class Program
    {
        static void client(AutoBuilder builder)
        {
            Waiter waiter = new Waiter(builder);
            waiter.CounstucrAuto();
            Auto auto = waiter.GetAuto();
            Console.WriteLine(auto);
        }
        static void Main(string[] args)
        {
            AutoBuilder bulder = new VolswagenCarBuilder();
            client(bulder);
        }
    }
    class Auto
    {
        public string Body { get; set; }
        public int Engine { get; set; }
        public int Wheels { get; set; }
        public string Gearbox {  get; set; }

        public override string ToString()
        {
            return $"Car with {Body},  {Engine}hp, {Wheels}R, {Gearbox}";
        }

    }
    abstract class AutoBuilder
    {
        protected Auto? auto;
        public Auto GetAuto() 
        {
            return auto;
        }
        public void CreateNewAuto()
        {
            auto = new Auto();

        }
        public abstract void BuildBody();
        public abstract void BuildEngine();
        public abstract void BuildWheels();
        public abstract void BuildGearbox();
    }
    class VolswagenCarBuilder : AutoBuilder
    {
        public override void BuildBody()
        {
            auto?.Body = "Coupe";
        }
        public override void BuildEngine()
        {
            auto?.Engine = 200;
        }
        public override void BuildWheels()
        {
            auto?.Wheels = 16;
        }
        public override void BuildGearbox()
        {
            auto?.Gearbox = "Manual";
        }
    }
    class BMWCarBuilder : AutoBuilder
    {
        public override void BuildBody()
        {
            auto?.Body = "Sedan";
        }
        public override void BuildEngine()
        {
            auto?.Engine = 100;
        }
        public override void BuildWheels()
        {
            auto?.Wheels = 17;
        }
        public override void BuildGearbox()
        {
            auto?.Gearbox = "Auto";
        }
    }
    class Waiter
    {
        AutoBuilder autoBuilder;
        public Waiter(AutoBuilder autoBuilder)
        { 
            this.autoBuilder = autoBuilder;
        }
        public Auto GetAuto()
        { 
            return autoBuilder.GetAuto();
        }
        public void CounstucrAuto()
        {
            autoBuilder.CreateNewAuto();
            autoBuilder.BuildBody();
            autoBuilder.BuildWheels();
            autoBuilder.BuildEngine();
            autoBuilder.BuildGearbox();
        }
    }
}