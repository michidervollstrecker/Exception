using System.Linq.Expressions;

string[] names = ["Alice","Bob","Charlie"];         //Corrct array initialization syntax 
try
{
    
    for (int i = 0; i <= 4; i++)
    {
       
        try
        {
            Console.WriteLine("Hier: {0}", names[i]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Out of range");
        }
        catch (Exception)
        {
            Console.WriteLine("Some other exception");
        }
    }
}
catch (Exception e)
{
    Console.WriteLine("Out of exception");
}
throw new Exception("Ich bin eine Ausnahme");  //Correct exception instantiation


