using Model;

namespace DataAccessLayer
{
    public interface IRepository
    {
        void Create(Student student);
        List<Student> ReadAll();
        Student ReadById(int id);
        void Delete(int id);
    }
}