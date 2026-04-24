namespace CarFactory
{
    public class ElectricEngineCar : ICarEngine
    {
        public int CarSpeed { get; private set; }

        public void Increase()
        {
            Speed++;
        }
        
        public void Decrease()
        {
            if (Speed > 0)
                Speed--;
        }

        public override string ToString()
        {
            return $"ElectricEngineCar";
        }
    }
}
