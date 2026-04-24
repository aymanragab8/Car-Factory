namespace CarFactory
{
    public class CarFactory
    {

        private IEngine CreateCarEngine(string carEngine)
        {
            carEngine = carEngine.ToLower();
            switch (carEngine)
            {
                case "gas":
                    return new GasEngine();

                case "electric":
                    return new ElectricEngine();

                case "hybrid":
                    return new HybridEngine();

                default:
                    throw new ArgumentException($"Engine '{carEngine}' isn't valid");
            }
        }

        public Car CreateCar(string carEngine)
        {
            IEngine engine = CreateCarEngine(carEngine);
            Console.WriteLine($"Car created with {engine}");
            return new Car(engine);
        }

        public void ReplaceEngine(Car car, string carEngine)
        {
            IEngine newEngine = CreateCarEngine(carEngine);
            car.SetCarEngine(newEngine);
        }
    }
}
