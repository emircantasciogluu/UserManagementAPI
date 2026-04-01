public class UserService
{
    private readonly List<User> _users = new();

    public IEnumerable<User> GetAllUsers() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public void Create(User user)
    {
        user.Id = _users.Count + 1;
        _users.Add(user);
    }

    public void Update(int id, User updatedUser)
    {
        var user = GetById(id);
        if(user != null)
        {
            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.Email = updatedUser.Email;
            user.Department = updatedUser.Department;
        }
    }

    public void Delete(int id)
    {
        var user = GetById(id);
        if(user != null)
        {
            _users.Remove(user);
        }
    }
}
