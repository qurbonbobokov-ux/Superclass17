/*class Program
{
    static void Main()
    {
        Student student = new Student("John Doe", "123 Main St");

        student.AddCourseGrade("Math", 85);
        student.AddCourseGrade("Science", 92);
        student.AddCourseGrade("History", 78);

        Console.WriteLine(student.ToString());
        student.PrintGrades();
        Console.WriteLine($"Average Grade: {student.GetAverageGrade():F2}");
        Console.WriteLine($"Number of courses: {student.GetCourseCount()}");

        for (int i = 0; i < 28; i++)
        {
            student.AddCourseGrade($"Course{i + 4}", 80 + i);
        }
        Console.WriteLine($"After adding many courses: {student.GetCourseCount()} courses");

        Teacher teacher = new Teacher("Jane Smith", "456 Oak Ave");

        Console.WriteLine(teacher.ToString());

        Console.WriteLine($"Add Math: {teacher.AddCourse("Math")}");
        Console.WriteLine($"Add Science: {teacher.AddCourse("Science")}");
        Console.WriteLine($"Add Math again (should fail): {teacher.AddCourse("Math")}");

        teacher.DisplayCourses();
        Console.WriteLine($"Available slots: {teacher.AvailableSlots}");

        Console.WriteLine($"Remove Science: {teacher.RemoveCourse("Science")}");
        Console.WriteLine($"Remove History (not exist): {teacher.RemoveCourse("History")}");

        teacher.DisplayCourses();
        Console.WriteLine($"Available slots: {teacher.AvailableSlots}");

        teacher.AddCourse("Physics");
        teacher.AddCourse("Chemistry");
        teacher.AddCourse("Biology");
        teacher.AddCourse("English");
        Console.WriteLine($"Add Literature (should fail): {teacher.AddCourse("Literature")}");

        teacher.DisplayCourses();
        Console.WriteLine($"Available slots: {teacher.AvailableSlots}");
        Console.WriteLine($"Total courses: {teacher.CourseCount}");
    }
}



*/


//Task2
//using System;
//
//public class BirdCount
//{
//    public static int[] LastWeek()
//    {
//        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
//    }
//}
//
//class Program
//{
//    static void Main()
//    {
//        // Test the LastWeek method
//        int[] lastWeek = BirdCount.LastWeek();
//
//        Console.WriteLine("Last week's bird counts:");
//        foreach (int count in lastWeek)
//        {
//            Console.Write(count + " ");
//        }
//        Console.WriteLine();
//    }
//}



//Task3

//using System;
//
//public class BirdCount
//{
//    private int[] birdsPerDay;
//
//    public BirdCount(int[] birdsPerDay)
//    {
//        this.birdsPerDay = birdsPerDay;
//    }
//
//    public static int[] LastWeek()
//    {
//        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
//    }
//
//    public int Today()
//    {
//        return birdsPerDay[birdsPerDay.Length - 1];
//    }
//}
//
//class Program
//{
//    static void Main()
//    {
//        int[] lastWeekCounts = BirdCount.LastWeek();
//        Console.WriteLine(string.Join(", ", lastWeekCounts));
//
//        BirdCount birdCount = new BirdCount(new int[] { 2, 5, 0, 4, 7, 8, 3 });
//        Console.WriteLine($"oday's count: {birdCount.Today()}");
//
//        BirdCount emptyDay = new BirdCount(new int[] { 0 });
//        Console.WriteLine($"Single day count: {emptyDay.Today()}");
//
//        BirdCount multipleDays = new BirdCount(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
//        Console.WriteLine($"Last day of multiple days: {multipleDays.Today()}");
//    }
//}

//Task4

//using System;
//
//public class BirdCount
//{
//    private int[] birdsPerDay;
//
//    public BirdCount(int[] birdsPerDay)
//    {
//        this.birdsPerDay = birdsPerDay;
//    }
//
//    public static int[] LastWeek()
//    {
//        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
//    }
//
//    public int Today()
//    {
//        return birdsPerDay[birdsPerDay.Length - 1];
//    }
//
//    public void IncrementTodaysCount()
//    {
//        birdsPerDay[birdsPerDay.Length - 1]++;
//    }
//}
//
//class Program
//{
//    static void Main()
//    {
//        int[] lastWeekCounts = BirdCount.LastWeek();
//        Console.WriteLine("Last week's bird counts:");
//        Console.WriteLine(string.Join(", ", lastWeekCounts));
//
//        int[] weeklyCounts = new int[] { 2, 5, 0, 4, 7, 8, 3 };
//        BirdCount birdCount = new BirdCount(weeklyCounts);
//
//        Console.WriteLine($"Initial today's count: {birdCount.Today()}");
//
//        birdCount.IncrementTodaysCount();
//        Console.WriteLine($"After first increment: {birdCount.Today()}");
//
//        birdCount.IncrementTodaysCount();
//        Console.WriteLine($"After second increment: {birdCount.Today()}");
//
//        Console.WriteLine(string.Join(", ", weeklyCounts));
//
//
//        BirdCount singleDay = new BirdCount(new int[] { 5 });
//        Console.WriteLine($"Single day initial: {singleDay.Today()}");
//        singleDay.IncrementTodaysCount();
//        Console.WriteLine($"Single day after increment: {singleDay.Today()}");
//
//        BirdCount multipleIncrements = new BirdCount(new int[] { 1, 2, 3, 4, 5 });
//        Console.WriteLine($"Multiple days initial last day: {multipleIncrements.Today()}");
//
//        for (int i = 0; i < 3; i++)
//        {
//            multipleIncrements.IncrementTodaysCount();
//            Console.WriteLine($"After increment {i + 1}: {multipleIncrements.Today()}");
//        }
//    }
//}
//




//Task5




using System;
using System.Linq;

public class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Length - 1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length - 1]++;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (int count in birdsPerDay)
        {
            if (count == 0)
            {
                return true;
            }
        }
        return false;
    }
}

class Program
{
    static void Main()
    {
        int[] lastWeekCounts = BirdCount.LastWeek();
        Console.WriteLine("Last week's bird counts:");
        Console.WriteLine(string.Join(", ", lastWeekCounts));


        int[] countsWithZero = new int[] { 2, 5, 0, 4, 7, 8, 3 };
        BirdCount birdCountWithZero = new BirdCount(countsWithZero);
        Console.WriteLine($"Counts: {string.Join(", ", countsWithZero)}");
        Console.WriteLine($"Has day without birds? {birdCountWithZero.HasDayWithoutBirds()}");

        int[] countsWithoutZero = new int[] { 2, 5, 1, 4, 7, 8, 3 };
        BirdCount birdCountWithoutZero = new BirdCount(countsWithoutZero);
        Console.WriteLine($"\nCounts: {string.Join(", ", countsWithoutZero)}");
        Console.WriteLine($"Has day without birds? {birdCountWithoutZero.HasDayWithoutBirds()}");

        BirdCount lastWeek = new BirdCount(BirdCount.LastWeek());
        Console.WriteLine($"\nLast week counts: {string.Join(", ", BirdCount.LastWeek())}");
        Console.WriteLine($"Has day without birds? {lastWeek.HasDayWithoutBirds()}");

        int[] countsWithMultipleZeros = new int[] { 0, 5, 0, 4, 0, 8, 3 };
        BirdCount birdCountMultipleZeros = new BirdCount(countsWithMultipleZeros);
        Console.WriteLine($"\nCounts with multiple zeros: {string.Join(", ", countsWithMultipleZeros)}");

        int[] emptyCounts = new int[] { };
        BirdCount emptyBirdCount = new BirdCount(emptyCounts);
        Console.WriteLine($"\nEmpty array: {string.Join(", ", emptyCounts)}");
        Console.WriteLine($"Has day without birds? {emptyBirdCount.HasDayWithoutBirds()}");

        int[] singleDayZero = new int[] { 0 };
        BirdCount singleZero = new BirdCount(singleDayZero);
        Console.WriteLine($"\nSingle day with zero: {string.Join(", ", singleDayZero)}");
        Console.WriteLine($"Has day without birds? {singleZero.HasDayWithoutBirds()}");
    }
}

