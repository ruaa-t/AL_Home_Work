namespace StudentsManagementProject;

public class Student
{
    public int Number { get; set; }
    public string FullName { get; set; }
    public string Governete { get; set; }
    public decimal FirstExamMark { get; set; }
    public decimal SecondExamMark { get; set; }
    public decimal FinalMark { get; set; }
    public Grade Grade { get; set; }


    public static Student Read()
    {
        var student = new Student();
        while (true)
        {
            try
            {
                Console.Write("Enter Student Number: ");
                student.Number = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter Full Name: ");
                student.FullName = Console.ReadLine();
                Console.Write("Enter Governete: ");
                student.Governete = Console.ReadLine();
                Console.Write("Enter First Exam Mark: ");
                student.FirstExamMark = Convert.ToDecimal(Console.ReadLine());
                Console.Write("Enter Second Exam Mark: ");
                student.SecondExamMark = Convert.ToDecimal(Console.ReadLine());

                student.FinalMark = (student.FirstExamMark + student.SecondExamMark) / 2;
                if (student.FinalMark < 50)
                    student.Grade = Grade.fail;
                else if (student.FinalMark < 65)
                    student.Grade = Grade.good;
                else if (student.FinalMark < 80)
                    student.Grade = Grade.veryGood;
                else
                    student.Grade = Grade.excellent;

                return student;
            }
            catch
            {
                Console.WriteLine("wrong input");
            }
        }
        
    }

    public override string ToString()
    {
        return $"Id: {Number}, Name: {FullName}, Governete: {Governete}, First Exam Mark: {FirstExamMark}, Second Exam Mark: {SecondExamMark}, Final Mark: {FinalMark}, Grade: {Grade}";
    }
}
public enum Grade
{
    fail,
    good,
    veryGood,
    excellent
}