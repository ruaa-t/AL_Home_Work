namespace StudentsManagementProject;

public class StudentsLinkedList : StudentOrganizer
{
    public LinkedListNode Head { get; set; }
    public LinkedListNode Tail { get; set; }

    public override void AddAtFirstStudent(Student student)
    {
        if (student == null) throw new ArgumentNullException(nameof(student));
        var node = new LinkedListNode(student);
        if (Head == null)
        {
            Head = Tail = node;
            return;
        }

        node.Next = Head;
        Head = node;
    }

    public override void AddAtLastStudent(Student student)
    {
        if (student == null) throw new ArgumentNullException(nameof(student));
        var node = new LinkedListNode(student);
        if (Tail == null)
        {
            Head = Tail = node;
            return;
        }

        Tail.Next = node;
        Tail = node;
    }

    public override List<Student> GetStudentsUpOverMark(decimal mark)
    {
        var result = new List<Student>();
        var current = Head;
        while (current != null)
        {
            var s = current.Student;
            if (s != null && s.FinalMark > mark)
            {
                result.Add(s);
            }

            current = current.Next;
        }

        return result;
    }

    public override void ListStudents()
    {
        if (Head == null)
        {
            Console.WriteLine("No students in the list.");
            return;
        }

        var current = Head;
        while (current != null)
        {
            var s = current.Student;
            if (s != null)
            {
                Console.WriteLine(s);
            }
            else
            {
                Console.WriteLine("Empty node");
            }

            current = current.Next;
        }
    }

    public override List<Student> OrganizeByFinalMark()
    {
        var students = ToStudentList();
        students.Sort((a, b) => b.FinalMark.CompareTo(a.FinalMark));
        return students;
    }

    public override List<Student> OrganizeByName()
    {
        var students = ToStudentList();
        students.Sort((a, b) => string.Compare(a.FullName, b.FullName, StringComparison.OrdinalIgnoreCase));
        return students;
    }

    public override void RemoveStudent(int id)
    {
        var current = Head;
        LinkedListNode previous = null;

        while (current != null)
        {
            var s = current.Student;
            if (s != null && s.Number == id)
            {
                if (previous == null)
                {
                    Head = current.Next;
                    if (Head == null)
                    {
                        Tail = null;
                    }
                }
                else
                {
                    previous.Next = current.Next;
                    if (current.Next == null)
                    {
                        Tail = previous;
                    }
                }

                return;
            }

            previous = current;
            current = current.Next;
        }
    }

    public override List<Student> SearchByStudentMark(decimal mark)
    {
        var result = new List<Student>();
        SearchRecursive(Head, mark, result);
        return result;
    }
    private void SearchRecursive(LinkedListNode current, decimal mark, List<Student> result)
    {
        if (current == null)
            return;
        var s = current.Student;
        if (s != null && s.FinalMark == mark)
        {
            result.Add(s);
        }
        SearchRecursive(current.Next, mark, result);
    }
    private List<Student> ToStudentList()
    {
        var list = new List<Student>();
        var current = Head;
        while (current != null)
        {
            if (current.Student != null) list.Add(current.Student);
            current = current.Next;
        }

        return list;
    }

    private void RebuildFromStudentList(List<Student> students)
    {
        Head = Tail = null;
        if (students == null || students.Count == 0) return;
        foreach (var s in students)
        {
            AddAtLastStudent(s);
        }
    }
}
