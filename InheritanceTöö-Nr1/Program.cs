namespace InheritanceTöö_Nr1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sõidukite süsteem");

            Vehicle V1 = new Car();
            V1.Name = "BMW";
            V1.Speed = 120;
            V1.Describe();

            Vehicle V2 = new Bicycle();
            V2.Name = "Trek";
            V2.Speed = 20;
            V2.Describe();
        }
    }
}
