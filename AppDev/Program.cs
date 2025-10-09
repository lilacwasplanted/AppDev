/*
 * In C#, there are ?? accessibility modifiers
 * Private
 * Public
 * Protected - The owning class and any subclasses
 * Internal - All classes within  the same assembly
 * Protected Internal - Union of Protected and Internal
 * Private Protected - Intersection of Protected and Internal
 */

using AppDev.Models;
using AppDev.Weeks;

internal class Program
{

    private static void Main(string[] args)
    {
    NumbGuessing ng = new NumbGuessing();

        wk1.Run();
        ng.Run();
    }
}
