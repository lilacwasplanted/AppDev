/*
 * In C#, there are ?? accessibility modifiers
 * Private
 * Public
 * Protected - The owning class and any subclasses
 * Internal - All classes within  the same assembly
 * Protected Internal
 * Private Protected
 */
internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Open Up The Door!");
    }
}
