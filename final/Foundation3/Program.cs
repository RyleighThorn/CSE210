using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Event> events = new List<Event>();
        Address address1 = new Address("555 Some Street", "Sugar", "USA", "New York");
        Lecture lecture1 = new Lecture("Jhon Smith", 500, "How to get good", "Mr. Smith shares his insights on how to focus in todays word what what it really means to 'lock in'.", "10:00am", "10/10/10", address1, "Lecture");
       
        events.Add(lecture1);

        Address address2 = new Address("777 Covet Ln.", "Yehaw", "USA", "Texas");
        outdoorActivities activities1 = new outdoorActivities("75 degrees, partly cloudy", "Able and Cats Wedding", "Come join Able and Cat for their special day", "11:00am", "20/11/27", address2, "outdoor activity");
        
        events.Add(activities1);

        Address address3 = new Address("123 Tea Time", "Londonia", "USA", "Florance");
        Reception reception1 = new Reception("ContactUs@email.com", "Marys Reception", "Lets celebrate the new year with Mary!", "11:00pm", "12/31/12", address3, "reception");
       
        events.Add(reception1);

        foreach (Event e in events)
        {
            if (e is Lecture lecture)
            {
                
                Console.WriteLine($" {lecture.getAllDetailsLecture()}\n {e.getDescription()}\n");
            }else if (e is outdoorActivities activities)
            {
                Console.WriteLine($" {activities.getAllDetailsOutdoor()}\n {e.getDescription()}\n");
            }else if (e is Reception reception)
            {
                Console.WriteLine($" {reception.getAllDetailsReception()}\n {e.getDescription()}\n");
            }
            
        }

    }
}