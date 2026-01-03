namespace StudentsManagementProject;

public abstract class StudentOrganizer
{
    public abstract void AddAtFirstStudent(Student student);
    public abstract void AddAtLastStudent(Student student);
    public abstract void RemoveStudent(int id);
    public abstract void ListStudents();
    public abstract List<Student> OrganizeByName();
    public abstract List<Student> OrganizeByFinalMark();
    public abstract List<Student> SearchByStudentMark(decimal mark);
    public abstract List<Student> GetStudentsUpOverMark(decimal mark);

}
