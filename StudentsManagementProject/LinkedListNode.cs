namespace StudentsManagementProject;

public class LinkedListNode
{
    public Student Student { get; set; }
    public LinkedListNode Next { get; set; }
    public LinkedListNode Prives { get; set; }
    public LinkedListNode(Student student)
    {
        Student = student;
    }
}
