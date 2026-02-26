using Superlass;

public class Teacher : Person
{
    private List<string> courses;
    private const int MAX_COURSES = 5;

    public Teacher(string name, string address) : base(name, address)
    {
        courses = new List<string>();
    }

    public bool AddCourse(string course)
    {
        if (courses.Contains(course))
        {
            return false; 
        }
        if (courses.Count < MAX_COURSES)
        {
            courses.Add(course);
            return true;
        }

        return false;
    }
    public bool RemoveCourse(string course)
    {
        return courses.Remove(course);
    }

    public override string ToString()
    {
        return $"Teacher: {base.ToString()}";
    }
    public void DisplayCourses()
    {
        Console.WriteLine("Current Courses:");
        foreach (var course in courses)
        {
            Console.WriteLine($"- {course}");
        }
    }
    public int AvailableSlots
    {
        get { return MAX_COURSES - courses.Count; }
    }
    public int CourseCount
    {
        get { return courses.Count; }
    }
}