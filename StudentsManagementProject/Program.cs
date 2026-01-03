namespace StudentsManagementProject;
public class Program
{

    static void Main(string[] args)
    {
        StudentOrganizer organizer;
        Console.WriteLine("""
            enter:
            1: to use Linked List
            2: to use binaryTree
            """);
        var chose = Convert.ToInt32(Console.ReadLine());
        if (chose == 1)
        {
            organizer = new StudentsLinkedList();
        }
        else
        {
            organizer = new StudentTree();
        }

        while (true)
        {

            Console.WriteLine("""
                0 : to exit
                1 : to enter student from the first
                2 : to enter student from the last
                3 : to remove student by number
                4 : to list all students
                5 : to organize by name
                6 : to organize by final mark
                7 : to search by student mark
                8 : to get students up over mark
                """);
            Console.Write("shoose:");
            var enterdChose = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" ");
            if (enterdChose == 0)
            {
                break;
            }

            switch (enterdChose)
            {
                case 1:
                    organizer.AddAtFirstStudent(Student.Read());
                    break;

                case 2:
                    organizer.AddAtLastStudent(Student.Read());
                    break;

                case 3:
                    Console.Write("enter student number to remove:");
                    var removeNumber = Convert.ToInt32(Console.ReadLine());
                    if (removeNumber == 0)
                    {
                        Console.WriteLine("invalid number");
                        break;
                    }
                    organizer.RemoveStudent(removeNumber);
                    break;

                case 4:
                    organizer.ListStudents();
                    break;

                case 5:

                    var nameResult = organizer.OrganizeByName();
                    foreach (var student in nameResult)
                    {
                        Console.WriteLine(student);
                    }
                    break;

                case 6:
                   var markResult= organizer.OrganizeByFinalMark();
                    foreach (var student in markResult)
                    {
                        Console.WriteLine(student);
                    }
                    break;

                case 7:
                    Console.Write("enter mark to search:");
                    var searchMark = Convert.ToDecimal(Console.ReadLine());
                    var foundStudents = organizer.SearchByStudentMark(searchMark);
                    if (foundStudents.Count == 0)
                    {
                        Console.WriteLine("no students found with the given mark.");
                    }
                    else
                    {
                        Console.WriteLine("students with the given mark:");
                        foreach (var student in foundStudents)
                        {
                            Console.WriteLine(student);
                        }
                    }
                    break;

                case 8:
                    Console.Write("enter mark to get students up over:");
                    var overMark = Convert.ToDecimal(Console.ReadLine());
                    var overMarkStudents = organizer.GetStudentsUpOverMark(overMark);
                    if (overMarkStudents.Count == 0)
                    {
                        Console.WriteLine("no students found over the given mark.");
                    }
                    else
                    {
                        Console.WriteLine("students over the given mark:");
                        foreach (var student in overMarkStudents)
                        {
                            Console.WriteLine(student);
                        }
                    }
                    break;

                default:
                    Console.WriteLine("invalid chose");
                    break;
            }
            Console.WriteLine(" ");
        }
    }
}