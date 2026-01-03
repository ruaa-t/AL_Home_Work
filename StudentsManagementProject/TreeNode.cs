namespace StudentsManagementProject;

public class TreeNode
{
    public Student Student { get; set; }
    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }
    public TreeNode(Student student)
    {
        Student = student;
    }
    public TreeNode()
    {
            
    }
}
