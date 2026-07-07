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
///solve task3 

class Program22
{
    static void Main22()
    {
        Console.WriteLine("=== Browsing History Stack ===");

        Stack<string> browsingHistory = new Stack<string>();

        for (int visitCounter = 1; visitCounter <= 3; visitCounter++)
        {
            Console.Write($"Enter website URL #{visitCounter}: ");
            string visitedUrl = Console.ReadLine()!;
            browsingHistory.Push(visitedUrl);
        }

        Console.WriteLine("\nPressing the back button...");
        string previousPage = browsingHistory.Pop();
        Console.WriteLine($"You landed back on: {previousPage}");
    }
}/////////////////////////////////////
//solve task4

class Program23
{
    static void Main23()
    {
        Console.WriteLine("-- Customer Service Queue --");

        Queue<string> customerLine = new Queue<string>();

        for (int customerCounter = 1; customerCounter <= 3; customerCounter++)
        {
            Console.Write("Enter customer #{customerCounter}'s name: ");
            string customerName = Console.ReadLine()!;
            customerLine.Enqueue(customerName);
        }

        Console.WriteLine("\nCalling the next customer...");
        string servedCustomer = customerLine.Dequeue();
        Console.WriteLine("Now serving: {servedCustomer}");
    }
}//////////////////////////////////////////////////////////////////
