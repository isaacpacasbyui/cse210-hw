using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        Video circuitVideo = new Video("Ohm's Law Explained", "Circuit Classroom", 420);
        circuitVideo.AddComment(new Comment("Sofia", "The resistor example made the formula clear."));
        circuitVideo.AddComment(new Comment("Mateo", "I'd like to see a series circuit next."));
        circuitVideo.AddComment(new Comment("Eva", "The diagram helped me follow the current path."));

        Video guitarVideo = new Video("Three Guitar Chords for Beginners", "Strum Studio", 540);
        guitarVideo.AddComment(new Comment("Lucas", "The slower demonstration helped me practice."));
        guitarVideo.AddComment(new Comment("Mia", "I'm working on switching between G and C."));
        guitarVideo.AddComment(new Comment("Daniel", "Could you show a simple strumming pattern?"));

        Video codingVideo = new Video("C# Lists in Five Minutes", "Code Workshop", 300);
        codingVideo.AddComment(new Comment("Valeria", "The foreach example was easy to follow."));
        codingVideo.AddComment(new Comment("Andres", "I used this to organize my practice exercises."));
        codingVideo.AddComment(new Comment("Emma", "The example helped me understand Add()."));

        List<Video> videos = new List<Video> { circuitVideo, guitarVideo, codingVideo };

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthSeconds()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  {comment.GetCommenterName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}
