using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic
    {
        public IRepository Repository { get; set; }

        public Logic(IRepository repository)
        {
            Repository = repository;
        }

        public int Count 
        { 
            get { return Repository.ReadAll().Count; } 
        }

        public static bool IsNameValid(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        public bool AddStudent(string name, string speciality, string group)
        {
            if (!IsNameValid(name))
                return false;

            var student = new Student
            {
                Name = name,
                Speciality = speciality,
                Group = group
            };
            
            Repository.Create(student);
            return true;
        }

        public void DeleteAt(int index)
        {
            var students = Repository.ReadAll();
            if (index >= 0 && index < students.Count)
            {
                Repository.Delete(students[index].Id);
            }
        }

        public List<string[]> GetTableRows()
        {
            return Repository.ReadAll()
                .Select(s => new[] { s.Name, s.Speciality, s.Group })
                .ToList();
        }

        public Dictionary<string, int> GetHistogram()
        {
            return Repository.ReadAll()
                .GroupBy(s => s.Speciality)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}