using System.ComponentModel.DataAnnotations;
using System;

namespace ClassTypes_Nr1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Phone p = new Phone();
            p.Name = "iPhone";
            p.TurnOn();
            p.Call();

            SmartWatch w = new SmartWatch();
            w.Name = "Garmin";
            w.TurnOn();
            w.ShowTime();
        }
    }

    //VIGA? Kas private class töötab siin?
    //Private class ei saa olla seal,
    //sest seal ei saa defineerida private, ega protected ja peab olema class või public
    class Logger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }

    //VIGA? Kas sealed on õigesti kasutatud?
    //Ei, sest sealed classe ei saa pärida programmis teiste classidega
    sealed class Helper
    {
        public void Help()
        {
            Console.WriteLine("Helping...");
        }
    }

    //VIGA? Kas siin on midagi puudu?
    //
    public class SmartWatch : Device
    {
        public void ShowTime()
        {
            Console.WriteLine(Name + " Shows time");
        }
    }

    //VIGA? Kas protected sobib siia?
    //Ei protected-it ei saa kasutada selles definitsioonis,
    //sest seda kasutatakse ka erienvates classides ja Main programmis
    class Phone : Device
    {
        public void Call()
        {
            Console.WriteLine(Name + " is calling");
        }
    }

    //VIGA? Kas see klass peak see olema private?
    //Elementi ei saa olla defineeritud privaatsena ja see peab olema lihtsalt class või public class,
    //sest seda kasutatakse erinevates classides ja seda on vaja siis ka kättesaadav teistele classidele
    public class Device
    {
        public string Name;
        public void TurnOn()
        {
            Console.WriteLine(Name + " is on");
        }
    }
}
