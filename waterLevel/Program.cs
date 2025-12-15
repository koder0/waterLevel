namespace waterLevel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tasks t = new Tasks();
            t.GenerateMeasurements();
            t.DisplayMeasurements();
        }
    }
}
