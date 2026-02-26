using Superlass;

public class Student :Person
{
    private List<string> courses;
    private List<int> grades;
    private const int MAX_COURSES = 30;

    public Student(string name, string address) : base(name, address)
    {
        courses = new List<string>();
        grades = new List<int>();
    }

    public void AddCourseGrade(string course, int grade)
    {
        if (courses.Count < MAX_COURSES)
        {
            courses.Add(course);
            grades.Add(grade);
        }
        else
        {
            Console.WriteLine("Cannot add more courses. Maximum limit reached.");
        }
    }

    public void PrintGrades()
    {
        Console.WriteLine("Student Grades:");
        for (int i = 0; i < courses.Count; i++)
        {
            Console.WriteLine($"{courses[i]}: {grades[i]}");
        }
    }

    public double GetAverageGrade()
    {
        if (grades.Count == 0)
        {
            return 0;

        } 
        return grades.Average();
    }

    public override string ToString()
    {
        return $"Student: {base.ToString()}";
    }
    public int GetCourseCount()
    {
        return courses.Count;
    }
}