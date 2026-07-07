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
