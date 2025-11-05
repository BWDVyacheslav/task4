using ClassLibrary1;
namespace program

{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("inner point");
            Console.WriteLine("\n");
            Person me = new Person("slav", 18, "student");
            me.logName();
            int birthYear = me.calcYearBirth();
            Console.WriteLine(birthYear);
        }
    }
}
