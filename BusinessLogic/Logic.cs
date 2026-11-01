using Model;

namespace BusinessLogic
{
    public class Logic
    {
        private List<Student> students = new List<Student>();

        public int Count { get { return students.Count; } }

        public static bool IsNameValid(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        public bool AddStudent(string name, string speciality, string group)
        {
            if (!IsNameValid(name))
                return false;

            students.Add(new Student
            {
                Name = name,
                Speciality = speciality,
                Group = group
            });
            return true;
        }

        public void DeleteStudent(string name, string speciality, string group)
        {
            var student = students.FirstOrDefault(s =>
                s.Name == name && s.Speciality == speciality && s.Group == group);

            if (student != null)
                students.Remove(student);
        }

        public void DeleteAt(int index)
        {
            if (index >= 0 && index < students.Count)
                students.RemoveAt(index);
        }

        public List<string[]> GetTableRows()
        {
            return students
                .Select(s => new[] { s.Name, s.Speciality, s.Group })
                .ToList();
        }

        public Dictionary<string, int> GetHistogram()
        {
            return students
                .GroupBy(s => s.Speciality)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
