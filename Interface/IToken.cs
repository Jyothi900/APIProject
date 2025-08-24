using APIProject.Models.APIProject.Models;

namespace APIProject.Interface
{
    public interface IToken
    {
        string GenerateToken(User user);

    }
}
