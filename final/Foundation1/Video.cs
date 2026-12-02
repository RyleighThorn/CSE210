using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> comment = new List<Comment>();

    //int count = comment.Count;
    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }
    public void addComment(Comment newComment)
    {
       comment.Add(newComment);//to make it so the list can be used, so it can actually store the comments
    }
    public int getCommentCount()
    {
        int count = comment.Count;
        return count;
    }
    public void displayDetails()
    {
        Console.WriteLine("");
        Console.WriteLine($"Video information - {_title} by {_author}. Length in seconds:{_length}. Comments: {getCommentCount()}");
        //would i instead call the count?
        foreach(Comment c in comment)
        {
            c.display();
        }
    }

}