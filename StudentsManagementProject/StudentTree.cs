using StudentsManagementProject;

public class StudentTree : StudentOrganizer
{
    public TreeNode Root { get; set; }

    private void Insert(Student student)
    {
        Root = InsertRecursive(Root, student);
    }

    private TreeNode InsertRecursive(TreeNode node, Student student)
    {
        if (node == null)
        {
            return new TreeNode { Student = student };
        }

        if (student.FinalMark < node.Student.FinalMark)
        {
            node.Left = InsertRecursive(node.Left, student);
        }
        else
        {
            node.Right = InsertRecursive(node.Right, student);
        }

        return node;
    }

    private void CollectStudents(TreeNode node, List<Student> list)
    {
        if (node == null) return;

        CollectStudents(node.Left, list);
        if (node.Student != null) list.Add(node.Student);
        CollectStudents(node.Right, list);
    }

    public override List<Student> GetStudentsUpOverMark(decimal mark)
    {
        var list = new List<Student>();
        CollectStudents(Root, list);
        return list.Where(s => s.FinalMark > mark).ToList();
    }

    public override void ListStudents()
    {
        var list = new List<Student>();
        CollectStudents(Root, list);

        foreach (var s in list)
        {
            Console.WriteLine(s);
        }
    }

    public override List<Student> OrganizeByFinalMark()
    {
        var list = new List<Student>();
        CollectStudents(Root, list);
        return list.OrderBy(st => st.FinalMark).ToList();
    }

    public override List<Student> OrganizeByName()
    {
        var list = new List<Student>();
        CollectStudents(Root, list);
        return list.OrderBy(st => st.FullName, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public override void RemoveStudent(int id)
    {
        Root = RemoveRecursive(Root, id);
    }

    private TreeNode RemoveRecursive(TreeNode node, int id)
    {
        if (node == null) return null;

        if (node.Student.Number == id)
        {
            if (node.Left == null && node.Right == null)
                return null;

            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            var successor = FindMin(node.Right);
            node.Student = successor.Student;
            node.Right = RemoveRecursive(node.Right, successor.Student.Number);
        }
        else if (id < node.Student.Number)
        {
            node.Left = RemoveRecursive(node.Left, id);
        }
        else
        {
            node.Right = RemoveRecursive(node.Right, id);
        }

        return node;
    }

    private TreeNode FindMin(TreeNode node)
    {
        while (node.Left != null)
            node = node.Left;
        return node;
    }

    public override List<Student> SearchByStudentMark(decimal mark)
    {
        var result = new List<Student>();
        SearchRecursive(Root, mark, result);
        return result;
    }

    private void SearchRecursive(TreeNode node, decimal mark, List<Student> result)
    {
        if (node == null) return;

        if (node.Student.FinalMark == mark)
            result.Add(node.Student);

        if (mark < node.Student.FinalMark)
            SearchRecursive(node.Left, mark, result);
        else
            SearchRecursive(node.Right, mark, result);
    }

    public override void AddAtFirstStudent(Student student)
    {
        Insert(student);
    }

    public override void AddAtLastStudent(Student student)
    {
        Insert(student);
    }
}
