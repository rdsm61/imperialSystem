

namespace imperialSystem
{
    class Distance
    {
        private int foot;
        private double inch;

        public Distance()
        {

        }

        public Distance(int foot, double inch)
        {
            this.foot = foot;
            this.inch = inch;
        }

        public static Distance operator +(Distance dist1, Distance dist2)
        {
            Distance dist3 = new Distance();
            dist3.inch = (dist1.inch + dist2.inch);
            dist3.foot = (dist1.foot + dist2.foot);
            
            if (dist3.inch > 12)
            {
                dist3.foot++;
                dist3.inch -= 12;
            }

            return dist3;
        }

        public static Distance operator -(Distance dist1, Distance dist2)
        {
            Distance dist3 = new Distance();
            double diff = dist1.inch + dist1.foot * 12 - dist2.inch - dist2.foot * 12;
            dist3.foot = (int)diff / 12;
            dist3.inch = diff - dist3.foot * 12;

            return dist3;
        }

        public static bool operator >(Distance dist1, Distance dist2)
        {
            if (dist1.foot*12 + dist1.inch - dist2.foot*12 - dist2.inch > 0)
            {
                return true;
            } else
            {
                return false;
            }
        }

        public static bool operator <= (Distance dist1, Distance dist2)
        {
            return !(dist1 > dist2);
        }

        public static bool operator <(Distance dist1, Distance dist2)
        {
            if (dist1.foot * 12 + dist1.inch - dist2.foot * 12 - dist2.inch < 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator >= (Distance dist1, Distance dist2)
        {
            return !(dist1 < dist2);
        }

        public static bool operator ==(Distance dist1, Distance dist2)
        {
            if (dist1.foot * 12 + dist1.inch - dist2.foot * 12 - dist2.inch == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator !=(Distance dist1, Distance dist2)
        {
            return !(dist1 == dist2);
        }


        public override string ToString()
        {
            string distStr = $"{this.foot}\'-{this.inch:N1}\"";
            return distStr;
        }



    }
}
