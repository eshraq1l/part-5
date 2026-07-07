/////////////// add file 
///////////////////////////////////////////////////////////////////////////////////////////
///add file for part 5 solution 
/////
///task1 
///

class Program20
{
    static void Main20()
    {
        Console.WriteLine("-- Fixed Grades Array --");

        int[] studentGrades = new int[5];

        for (int gradeIndex = 0; gradeIndex < studentGrades.Length; gradeIndex++)
        {
            Console.Write("Enter grade {gradeIndex + 1}: ");
            studentGrades[gradeIndex] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nHere are all the grades you entered:");
        foreach (int singleGrade in studentGrades)
        {
            Console.WriteLine(singleGrade);
        }
    }
}///////////////////////////////////////////////
//solve task 2
class Program21
{
    static void Main21()
    {
        Console.WriteLine("-- Dynamic To-Do List --");

        List<string> toDoItems = new List<string>();

        for (int taskCounter = 1; taskCounter <= 5; taskCounter++)
        {
            Console.Write("Enter task #{taskCounter}: ");
            string taskEntry = Console.ReadLine()!;
            toDoItems.Add(taskEntry);
        }

        Console.WriteLine("\nYour to-do list:");
        int displayNumber = 1;
        foreach (string toDoItem in toDoItems)
        {
            Console.WriteLine("{displayNumber}. {toDoItem}");
            displayNumber++;
        }
    }
}//////////////////////////////////////////////
