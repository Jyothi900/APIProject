using Xunit;
using Moq;
using APIProject.Interface;
using APIProject.Models;
using APIProject.Service;

namespace TestProject1
{
    public class CompanyServiceTests
    {
        private readonly Mock<IIndustryAPI<Company>> _mockCompanyRepo;
        private readonly Mock<IOperation<Company>> _mockOperation;
        private readonly CompanyService _companyService;

        public CompanyServiceTests()
        {
            _mockCompanyRepo = new Mock<IIndustryAPI<Company>>();
            _mockOperation = new Mock<IOperation<Company>>();
            _companyService = new CompanyService(_mockCompanyRepo.Object, _mockOperation.Object);
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnCompanies()
        {
            // Arrange
            var companies = new List<Company>
            {
                new Company { CompanyId = "COM001", Name = "kanini" },
                new Company { CompanyId = "COM002", Name = "Zomato" }
            };
            _mockCompanyRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(companies);
            // Act
            var result = await _companyService.GetAllAsync();
            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, c => c.Name == "kanini");
        }

        [Fact]
        public async Task AddAsync_ShouldReturnAddedCompany()
        {
            // Arrange
            var company = new Company { Name = "kanini" };
            var savedCompany = new Company { CompanyId = "COM003", Name = "kanini" };

            _mockCompanyRepo.Setup(repo => repo.AddAsync(company)).ReturnsAsync(savedCompany);

            var result = await _companyService.AddAsync(company);

            Assert.Equal("COM003", result.CompanyId);
            Assert.Equal("kanini", result.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenCompanyExists()
        {
            _mockCompanyRepo.Setup(repo => repo.DeleteAsync("COM001")).ReturnsAsync(true);

            var result = await _companyService.DeleteAsync("COM001");

            Assert.True(result);
        }

        [Fact]
        public async Task CountAsync_ShouldReturnCorrectCount()
        {
            _mockOperation.Setup(op => op.CountAsync()).ReturnsAsync(5);

            var result = await _companyService.CountAsync();

            Assert.Equal(5, result);
        }
        [Fact]
        public async Task GetByIdAsync_ShouldReturnCompany_WhenExists()
        {
            
            var company = new Company { CompanyId = "COM001", Name = "Kanini" };
            _mockCompanyRepo.Setup(repo => repo.GetByIdAsync("COM001")).ReturnsAsync(company);

            var result = await _companyService.GetByIdAsync("COM001");

            Assert.NotNull(result);
            Assert.Equal("Kanini", result.Name);
        }
        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            _mockCompanyRepo.Setup(repo => repo.GetByIdAsync("INVALID"))!.ReturnsAsync((Company?)null);

            var result = await _companyService.GetByIdAsync("INVALID");

            Assert.Null(result);
        }
        [Fact]
        public async Task SearchByNameAsync_ShouldReturnMatchingCompanies()
        {
           
            var companies = new List<Company>
            {
                new Company { CompanyId = "COM001", Name = "Kanini" },
                new Company { CompanyId = "COM002", Name = "Jio" }
            };
            _mockCompanyRepo.Setup(repo => repo.SearchByNameAsync("Kanini"))
                .ReturnsAsync(companies.Where(c => c.Name == "Kanini"));
            // Act
            var result = await _companyService.SearchByNameAsync("Kanini");

            // Assert
            Assert.Single(result);
            Assert.Equal("Kanini", result.First().Name);
        }


    }
}
