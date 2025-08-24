using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OOP03_Part03
{
    public class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            totalSeconds %= 3600;
            Minutes = totalSeconds / 60;
            Seconds = totalSeconds % 60;
        }

        public override string ToString()
        {
            if (Hours > 0)
                return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
            else if (Minutes > 0)
                return $"Minutes: {Minutes}, Seconds: {Seconds}";
            else
                return $"Seconds: {Seconds}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Duration d)
                return Hours == d.Hours && Minutes == d.Minutes && Seconds == d.Seconds;
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Hours.GetHashCode();
                hash = hash * 23 + Minutes.GetHashCode();
                hash = hash * 23 + Seconds.GetHashCode();
                return hash;
            }
        }

        private int ToSeconds() => Hours * 3600 + Minutes * 60 + Seconds;

        public static Duration operator +(Duration d1, Duration d2)
            => new Duration(d1.ToSeconds() + d2.ToSeconds());

        public static Duration operator +(Duration d1, int seconds)
            => new Duration(d1.ToSeconds() + seconds);

        public static Duration operator +(int seconds, Duration d1)
            => new Duration(d1.ToSeconds() + seconds);

        public static Duration operator -(Duration d1, Duration d2)
            => new Duration(d1.ToSeconds() - d2.ToSeconds());

        public static Duration operator ++(Duration d1)
            => new Duration(d1.ToSeconds() + 60);

        public static Duration operator --(Duration d1)
            => new Duration(d1.ToSeconds() - 60);

        public static bool operator >(Duration d1, Duration d2)
            => d1.ToSeconds() > d2.ToSeconds();

        public static bool operator <(Duration d1, Duration d2)
            => d1.ToSeconds() < d2.ToSeconds();

        public static bool operator <=(Duration d1, Duration d2)
            => d1.ToSeconds() <= d2.ToSeconds();

        public static bool operator >=(Duration d1, Duration d2)
            => d1.ToSeconds() >= d2.ToSeconds();

        public static implicit operator bool(Duration d1)
            => d1.ToSeconds() > 0;

        public static explicit operator DateTime(Duration d1)
            => new DateTime(2025, 1, 1).AddSeconds(d1.ToSeconds());
    }
}
