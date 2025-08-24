using APIProject.Controllers;
using APIProject.Models.APIProject.Models;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TestProject1
{
    public class TokenServiceTest
    {
        [Fact]
        public void GenerateToken_Creates_Jwt_With_Email_And_Role()
        {
            var set = new Dictionary<string, string> {
                { "TokenKey", "dfsdkfksdfjkdfklfdfsdfdfdfdfasdf" }
            };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(set)
                .Build();

            var service = new TokenService(config);

            var user = new User { Email = "jyothi@gmail.com", Role = "Admin" };

            var token = service.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "jyothi@gmail.com");
            Assert.Contains(jwt.Claims, c => c.Type == "role" && c.Value == "Admin");


        }
    }
}
