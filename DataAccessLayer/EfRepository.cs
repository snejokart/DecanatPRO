using Model;

namespace DataAccessLayer
{
    public class EfRepository : IRepository
    {
        public void Create(Student student)
        {
            using var context = new AppDbContext();
            context.Students.Add(student);
            context.SaveChanges();
        }

        public List<Student> ReadAll()
        {
            using var context = new AppDbContext();
            return context.Students.ToList();
        }

        public Student? ReadById(int id)
        {
            using var context = new AppDbContext();
            return context.Students.Find(id);
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var student = context.Students.Find(id);
            if (student != null)
            {
                context.Students.Remove(student);
                context.SaveChanges();
            }
        }
    }
}