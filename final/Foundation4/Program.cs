using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
       List<Activity> activities = new List<Activity>();
       Running running = new Running("05 Oct 2024", 15, "Running", 5.5);
       Cycling cycling = new Cycling("15 Jan 2015", 60, "Cycling", 25);
       Swimming swimming = new Swimming("20 Sep 2026", 30, "Swimming", 25);
       Rowing rowing = new Rowing("23 Nov 2019", 40, "Rowing", 30, 80);
       activities.Add(running);
       activities.Add(cycling);
       activities.Add(swimming);
       activities.Add(rowing);

        foreach(Activity a in activities)
        {
            Console.WriteLine($"{a.getSummary()}");
        }
    }
}