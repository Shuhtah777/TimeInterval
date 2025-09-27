using System;
using System.Globalization;

class Program
{
    public class TimeInterval
    {

        private readonly int start;
        private readonly int end;

        //1. Contract object
        public override string ToString()
        {
            return $"[{MinutesToString(start)}-{MinutesToString(end)}]";
        }

        public override bool Equals(object? obj)
        {
            if (obj is TimeInterval other)
            {
                return this.start == other.start && this.end == other.end;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(start, end);
        }

        //2.Constructors
        public TimeInterval(int startMinutes, int endMinutes)
        {
            if (startMinutes < 0 || endMinutes < 0 || startMinutes > 24 * 60 || endMinutes > 24 * 60)
                throw new ArgumentOutOfRangeException(nameof(start), "Start time must be between 0 and 1439 minutes.");
            if (endMinutes < startMinutes)
                throw new ArgumentException("Start time must be less than end time.");
            start = startMinutes;
            end = endMinutes;
        }

        public TimeInterval(string interval)
        {
            if (string.IsNullOrWhiteSpace(interval))
                throw new ArgumentNullException("String cannot be empty");

            var parts = interval.Split('-', '–');
            if (parts.Length != 2)
                throw new FormatException("Interval string must be in the format '[HH:MM-HH:MM]'.");
            start = ParseTime(parts[0].Trim());
            end = ParseTime(parts[1].Trim());
            if (end < start)
                throw new ArgumentException("Start time must be less than end time.");
        }
        public static TimeInterval FromString(string s) => new TimeInterval(s);

        //3. Methods
        public int Length() => end - start;

        public bool Overlaps(TimeInterval other)
        {
            return !(other.end <= this.start || other.start >= this.end);
        }

        public bool Overlaps(int minute)
        {
            return minute >= start && minute <= end;
        }

        //4. Indexators
        public int this[int i]
        {
            get
            {
                return i switch
                {
                    0 => start,
                    1 => end,
                    _ => throw new IndexOutOfRangeException("Index must be 0 (start) or 1 (end)")
                };
            }
        }

        public int this[string name]
        {
            get
            {
                switch (name.ToLower())
                {
                    case "start": return start;
                    case "end": return end;
                    default: throw new ArgumentException("Можливі значення лише 'start' або 'end'.");
                }
            }
        }

        //5. Operators
        public static bool operator ==(TimeInterval a, TimeInterval b) => a.Equals(b);
        public static bool operator !=(TimeInterval a, TimeInterval b) => !a.Equals(b);

        public static TimeInterval operator +(TimeInterval a, TimeInterval b)
        {
            return new TimeInterval(Math.Min(a.start, b.start), Math.Max(a.end, b.end));
        }

        public static TimeInterval operator *(TimeInterval a, TimeInterval b)
        {
            int s = Math.Max(a.start, b.start);
            int e = Math.Min(a.end, b.end);
            if (s >= e)
                return new TimeInterval(s, s);
            return new TimeInterval(s, e);
        }

        //6. Transformations
        public static explicit operator int(TimeInterval t) => t.Length();

        //7. Bonus
        public static bool operator true(TimeInterval t) => t.Length() > 0;
        public static bool operator false(TimeInterval t) => t.Length() <= 0;

        public static TimeInterval operator &(TimeInterval a, TimeInterval b) => a * b;
        public static TimeInterval operator |(TimeInterval a, TimeInterval b) => a + b;

        //Auxiliary methods

        private static int ParseTime(string s)
        {
            if (!DateTime.TryParseExact(s, "HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var time))
                throw new FormatException($"Невірний формат часу: {s}");
            return (int)time.TimeOfDay.TotalMinutes;
        }

        private static string MinutesToString(int minutes)
        {
            int h = minutes / 60;
            int m = minutes % 60;
            return $"{h:D2}:{m:D2}";
        }

    }


    static void Main()
    {
        Console.WriteLine("Введіть перший інтервал у форматі HH:mm-HH:mm (наприклад, 09:30-11:15):");
        string input1 = Console.ReadLine();
        var t1 = new TimeInterval(input1);

        Console.WriteLine("Введіть другий інтервал у форматі HH:mm-HH:mm (наприклад, 10:00-12:00):");
        string input2 = Console.ReadLine();
        var t2 = new TimeInterval(input2);

        Console.WriteLine();
        Console.WriteLine("Інтервал 1: " + t1);
        Console.WriteLine("Інтервал 2: " + t2);

        Console.WriteLine("Довжина інтервалу 1 (хв): " + (int)t1);
        Console.WriteLine("Довжина інтервалу 2 (хв): " + (int)t2);

        Console.WriteLine("Перетинаються? " + t1.Overlaps(t2));

        var union = t1 + t2;
        Console.WriteLine("Об'єднання: " + union);

        var intersect = t1 * t2;
        Console.WriteLine("Перетин: " + intersect);

        Console.WriteLine("Start інтервалу 1 (індексатор [0]): " + t1[0] + " хв від півночі");
        Console.WriteLine("End інтервалу 1 (індексатор [\"end\"]): " + t1["end"] + " хв від півночі");
    }
}

