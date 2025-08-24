using APIProject.Controllers;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using static APIProject.DTOs.FindDetailsDto;

namespace TestProject1
{
    public class FindDetailsControllerTests
    {
        private readonly Mock<IFindDetails> _mockService;
        private readonly FindDetailsController _controller;

        public FindDetailsControllerTests()
        {
            _mockService = new Mock<IFindDetails>();
            _controller = new FindDetailsController(_mockService.Object);
        }

        [Fact]
        public async Task GetCompaniesByIndustry_ShouldReturnOk_WithCompanies()
        {
            var companies = new List<Company>
            {
                new Company { CompanyId = "COM001", Name = "Ecommerce" },
                new Company { CompanyId = "COM002", Name = "Textile" }
            };

            _mockService.Setup(s => s.SearchCompaniesByIndustryAsync("IND001"))
                        .ReturnsAsync(companies);
            var result = await _controller.GetCompaniesByIndustry("IND001");
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnCompanies = Assert.IsAssignableFrom<IEnumerable<Company>>(okResult.Value);
            Assert.Equal(2, ((List<Company>)returnCompanies).Count);
        }

        [Fact]
        public async Task GetIndustriesByCompany_ShouldReturnOk_WithIndustries()
        {
           
            var industries = new List<Industry>
            {
                new Industry { IndustryId = "IND001", Name = "Tech" },
                new Industry { IndustryId = "IND002", Name = "Finance" }
            };

            _mockService.Setup(s => s.SearchIndustriesByCompanyAsync("COM001"))
                        .ReturnsAsync(industries);

            var result = await _controller.GetIndustriesByCompany("COM001");
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnIndustries = Assert.IsAssignableFrom<IEnumerable<Industry>>(okResult.Value);
            Assert.Equal(2, ((List<Industry>)returnIndustries).Count);
        }

        [Fact]
        public async Task GetEmployeesBySalaryRange_ShouldReturnOk_WithEmployees()
        {

            var employees = new List<Employee>
            {
                new Employee { EmployeeId = "EMP001", EmpName = "Jyothi", Salary = 5000 },
                new Employee { EmployeeId = "EMP002", EmpName = "Ravi", Salary = 7000 }
            };

            _mockService.Setup(s => s.SearchEmployeesBySalaryRangeAsync(4000, 8000))
                        .ReturnsAsync(employees);

            var result = await _controller.GetEmployeesBySalaryRange(4000, 8000);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnEmployees = Assert.IsAssignableFrom<IEnumerable<Employee>>(okResult.Value);
            Assert.Equal(2, ((List<Employee>)returnEmployees).Count);
        }

        [Fact]
        public async Task GetCompaniesByIndustryName_ShouldReturnOk_WithCompanies()
        {
            
            var companies = new List<CompanyIdNameDto>
            {
                new CompanyIdNameDto { CompanyId = "COM001", Name = "Jio" },
                new CompanyIdNameDto { CompanyId = "COM002", Name = "Airtel" }
            };

            _mockService.Setup(s => s.SearchCompaniesByIndustryNameAsync("Tech"))
                        .ReturnsAsync(companies);

            var result = await _controller.GetCompaniesByIndustryName("Tech");

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnCompanies = Assert.IsAssignableFrom<IEnumerable<CompanyIdNameDto>>(okResult.Value);
            Assert.Equal(2, ((List<CompanyIdNameDto>)returnCompanies).Count);
        }
    }
}
