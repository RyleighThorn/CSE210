using System;

class Program
{
    static void Main()
    {

        List<Video> v = new List<Video>();
        Video video1 = new Video("How to knit for beginners", "Jane Chap", 551);
        
        Comment comment1 = new Comment("Mary D.", "Very helpful");
         Comment comment2 = new Comment("Headda Lettuce", "First");
          Comment comment3 = new Comment("Abby Birthday", "Wish I had hands");
        video1.addComment(comment1); //in the video info, add the comment from video class, using info from comment1
        video1.addComment(comment2);
        video1.addComment(comment3);
        v.Add(video1);


        Video video2 = new Video("All barbie movies ranked", "NuclearCaterpillar", 1112);
        
        Comment comment4 = new Comment("Sean Shawn", "Iconic");
         Comment comment5 = new Comment("Ivvona Party", "Wish they never made that nutcraker remake");
          Comment comment6 = new Comment("Bagel Seed", "Love how unhinged the old movies where");
          Comment comment10 = new Comment("Lean Al", "Ok");
        video2.addComment(comment4); 
        video2.addComment(comment5);
        video2.addComment(comment6);
        video2.addComment(comment10);
        v.Add(video2);


        Video video3 = new Video("Stop procrastinating your finals ", "Heck Nah", 120);
        
        Comment comment7 = new Comment("Ryleigh Thorn", "What do you think I'm doing");
         Comment comment8 = new Comment("Mia Mentalstate", "I want a nap");
          Comment comment9 = new Comment("Illiterate Me", "This would be easier if I could read");
        video3.addComment(comment7); 
        video3.addComment(comment8);
        video3.addComment(comment9);
        v.Add(video3);

        foreach(Video save in v)
        {
            save.displayDetails();
        }
    }
}