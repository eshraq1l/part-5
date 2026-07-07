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
//solve task5 


class Program24
{
    static void Main24()
    {
        Console.WriteLine("-- Array Grade Range --");

        int[] examGrades = new int[5];

        for (int gradeIndex = 0; gradeIndex < examGrades.Length; gradeIndex++)
        {
            Console.Write("Enter grade {gradeIndex + 1}: ");
            examGrades[gradeIndex] = Convert.ToInt32(Console.ReadLine());
        }

        Array.Sort(examGrades);

        int lowestGrade = examGrades[0];
        int highestGrade = examGrades[examGrades.Length - 1];

        int gradeTotal = 0;
        for (int gradeIndex = 0; gradeIndex < examGrades.Length; gradeIndex++)
        {
            gradeTotal += examGrades[gradeIndex];
        }
        double averageGrade = gradeTotal / 5.0;

        Console.WriteLine("\nLowest grade: {lowestGrade}");
        Console.WriteLine("Highest grade: {highestGrade}");
        Console.WriteLine("Average grade: {averageGrade}");
    }
}//////////////////////////////////////////////////////

///solve task 6


class Program25
{
    static void Main25()
    {
        Console.WriteLine("-- Filtered Shopping List --");

        List<string> shoppingList = new List<string>();

        Console.WriteLine("Enter shopping items one by one, type 'done' when you're finished.");
        string currentEntry = Console.ReadLine()!;

        while (currentEntry.ToLower() != "done")
        {
            shoppingList.Add(currentEntry);
            currentEntry = Console.ReadLine()!;
        }

        Console.WriteLine("\nYour shopping list before removal:");
        foreach (string listedItem in shoppingList)
        {
            Console.WriteLine($"- {listedItem}");
        }

        Console.Write("\nWhich item would you like to remove? ");
        string itemToRemove = Console.ReadLine()!;
        shoppingList.Remove(itemToRemove);

        Console.WriteLine("\nYour shopping list after removal:");
        foreach (string listedItem in shoppingList)
        {
            Console.WriteLine($"- {listedItem}");
        }
    }
}
//////////////////////////////////////////////////////////////////////////////
/////solve task 7

class Program26
{
    static void Main26()
    {
        Console.WriteLine("-- High Score Podium --");

        List<int> gameScores = new List<int>();

        for (int scoreCounter = 1; scoreCounter <= 5; scoreCounter++)
        {
            Console.Write("Enter score #{scoreCounter}: ");
            int scoreEntry = Convert.ToInt32(Console.ReadLine());
            gameScores.Add(scoreEntry);
        }

        gameScores.Sort();
        gameScores.Reverse();

        Console.WriteLine("\n----- Podium -----");
        Console.WriteLine("1st place: {gameScores[0]}");
        Console.WriteLine("2nd place: {gameScores[1]}");
        Console.WriteLine("3rd place: {gameScores[2]}");
    }
}////////////////////////////////////////////////////
//solve task 8
class Program27
{
    static void Main27()
    {
        Console.WriteLine("-- Undo Last Action --");

        Stack<string> actionHistory = new Stack<string>();

        Console.WriteLine("Type the actions you performed, one at a time. Type 'stop' when you're done.");
        string currentAction = Console.ReadLine()!;

        while (currentAction.ToLower() != "stop")
        {
            actionHistory.Push(currentAction);
            currentAction = Console.ReadLine()!;
        }

        Console.WriteLine("\nUndoing the last two actions...");

        string firstUndo = actionHistory.Pop();
        Console.WriteLine($"Undone: {firstUndo}");

        string secondUndo = actionHistory.Pop();
        Console.WriteLine($"Undone: {secondUndo}");

        Console.WriteLine("\nActions still remaining on the stack:");
        foreach (string remainingAction in actionHistory)
        {
            Console.WriteLine($"- {remainingAction}");
        }
    }
}
/////////////////////////////////////////////////////////
///solve task 9

class Program28
{
    static double CalculateAverage(List<int> gradesList)
    {
        int runningTotal = 0;
        foreach (int gradeValue in gradesList)
        {
            runningTotal += gradeValue;
        }
        return runningTotal / (double)gradesList.Count;
    }

    static int FindFirstFailing(List<int> gradesList)
    {
        return gradesList.Find(gradeValue => gradeValue < 60);
    }

    static void Main28()
    {
        Console.WriteLine("-- Grade Analyzer --");

        Console.Write("How many grades would you like to enter? ");
        int gradeCount = Convert.ToInt32(Console.ReadLine());

        List<int> enteredGrades = new List<int>();

        for (int gradeIndex = 1; gradeIndex <= gradeCount; gradeIndex++)
        {
            Console.Write("Enter grade #{gradeIndex}: ");
            int gradeValue = Convert.ToInt32(Console.ReadLine());
            enteredGrades.Add(gradeValue);
        }

        double classAverage = CalculateAverage(enteredGrades);
        int firstFailingGrade = FindFirstFailing(enteredGrades);

        Console.WriteLine("\nClass average: {classAverage}");

        if (firstFailingGrade == 0)
        {
            Console.WriteLine("No failing grades found (nothing below 60).");
        }
        else
        {
            Console.WriteLine("First failing grade found: {firstFailingGrade}");
        }
    }
}////////////////////////////////////////////////////
///solve task 10

class Program29
{
    static Queue<string> RemoveJob(Queue<string> originalQueue, string jobNameToCancel)
    {
        Queue<string> updatedQueue = new Queue<string>();

        while (originalQueue.Count > 0)
        {
            string currentJob = originalQueue.Dequeue();
            if (currentJob != jobNameToCancel)
            {
                updatedQueue.Enqueue(currentJob);
            }
        }

        return updatedQueue;
    }

    static void Main29()
    {
        Console.WriteLine("-- Print Queue Manager --");

        Queue<string> printJobs = new Queue<string>();

        Console.WriteLine("Enter print job names one by one, type 'done' when you're finished.");
        string jobEntry = Console.ReadLine()!;

        while (jobEntry.ToLower() != "done")
        {
            printJobs.Enqueue(jobEntry);
            jobEntry = Console.ReadLine()!;
        }

        Console.WriteLine("\nPrint queue before cancellation:");
        foreach (string queuedJob in printJobs)
        {
            Console.WriteLine("- {queuedJob}");
        }

        Console.Write("\nWhich job would you like to cancel? ");
        string jobToCancel = Console.ReadLine()!;

        printJobs = RemoveJob(printJobs, jobToCancel);

        Console.WriteLine("\nPrint queue after cancellation:");
        foreach (string queuedJob in printJobs)
        {
            Console.WriteLine("- {queuedJob}");
        }
    }
}