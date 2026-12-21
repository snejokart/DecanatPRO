using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic
    {
        private readonly IRepository _repository;

        public Logic(IRepository repository)
        {
            _repository = repository;
        }

        public int Count 
        { 
            get { return _repository.ReadAll().Count; } 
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
            
            _repository.Create(student);
            return true;
        }

        public void DeleteAt(int index)
        {
            var students = _repository.ReadAll();
            if (index >= 0 && index < students.Count)
            {
                _repository.Delete(students[index].Id);
            }
        }

        public List<string[]> GetTableRows()
        {
            return _repository.ReadAll()
                .Select(s => new[] { s.Name, s.Speciality, s.Group })
                .ToList();
        }

        public Dictionary<string, int> GetHistogram()
        {
            return _repository.ReadAll()
                .GroupBy(s => s.Speciality)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}