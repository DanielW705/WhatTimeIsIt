using WhatTimeIsIt.Solution;

public class Program
{
    private static readonly Solution _solution = new Solution();
    public static void Main(string[] args)
    {
        Console.WriteLine(_solution.GetTimeFromNumbers("5","0"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","1"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","10"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","15"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","30"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","40"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","45"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","47"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","28"));
        Console.WriteLine(_solution.GetTimeFromNumbers("12","0"));
        Console.WriteLine(_solution.GetTimeFromNumbers("3","59"));
        Console.WriteLine(_solution.GetTimeFromNumbers("4","5"));
        Console.WriteLine(_solution.GetTimeFromNumbers("5","40"));
    }
}