public interface IPersDb
{
    List<Person> GetAll();
    Person GetById(long id);
}