using System;

namespace imperialSystem
{
    struct Distance
    {
        public int foot;
        public int inch;
    }
    class imperialDistance
    {
        static void Main(string[] args)
        {
            Distance dist1, dist2, dist3;
            Console.WriteLine("Enter first distance:");
            Console.WriteLine("Enter feet");
            dist1.foot = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter inches");
            dist1.inch = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter second distance:");
            Console.WriteLine("Enter feet");
            dist2.foot = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter inches");
            dist2.inch = int.Parse(Console.ReadLine());

            dist3.inch = dist1.inch + dist2.inch;
            dist3.foot = dist1.foot + dist2.foot;

            dist3.foot += dist3.inch / 12;
            dist3.inch %= 12;

            Console.WriteLine("{0}\'-{1}\" + {2}\'-{3}\" = {4}\'-{5}\"",
                dist1.foot, dist1.inch, dist2.foot, dist2.inch, dist3.foot, dist3.inch);

        }
    }
}
