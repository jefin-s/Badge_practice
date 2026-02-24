using Badge_practice.Interface;
using Badge_practice.Models;

namespace Badge_practice.Services
{
    public class PersonSerivce:IpersonService
    {
        private static List<Person> Person = new List<Person>()
        {
            new Person{Id=1,Name="jefin",Description="dotnet",Age=22}
        };


        public List<Person> GetAll()
        {
            return Person;
        }
        public void AddPerson(Person person)
        {
            Person.Add(person);
        }

        public void updatePerson(int id, Person person)
        {
            var existng = Person.FirstOrDefault(p => p.Id == id);
            if (existng == null)
                throw new Exception("not found");
            existng.Name = person.Name;
            existng.Description = person.Description;
            existng.Age = person.Age;
        }

        public bool Delete(int id)
        {
            var existng = Person.FirstOrDefault(p => p.Id == id);
            if (existng == null)
                return false;
            Person.Remove(existng);
            return true;
        }
       public Person Get(int id)
        {
            var existing =Person.FirstOrDefault(p => p.Id == id);
           
            return existing;
        }
    }
}
