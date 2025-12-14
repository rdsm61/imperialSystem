using System;

namespace imperialSystem
{
    
    class Program
    {
        static void Main(string[] args)
        {
            Distance dist1, dist2, distSum, distDif;

            dist1 = new Distance(5, 4.1);
            dist2 = new Distance(7, 8.3);

            distSum = dist1 + dist2;
            distDif = dist1 - dist2;

            Console.WriteLine("{0} + {1} = {2}", dist1, dist2, distSum);
            Console.WriteLine("{0} - {1} = {2}", dist1, dist2, distDif);

            Console.WriteLine("{0} is greater than {1} is {2}", dist1, dist2, dist1 > dist2);
            Console.WriteLine("{0} is less than {1} is {2}", dist1, dist2, dist1 < dist2);
        }
    }
}
