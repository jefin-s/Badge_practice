using Badge_practice.Models;

namespace Badge_practice.Interface
{
    public interface IpersonService
    {

        List<Person> GetAll();
        Person Get(int id);
        void AddPerson(Person person);
        void updatePerson(int id,Person person);
        bool Delete(int id);
    }

}
