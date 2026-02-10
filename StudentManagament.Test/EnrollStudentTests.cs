using StudentManagement.BL.Interfaces;
using StudentManagement.DL.Interfaces;
using StudentManagement.Models.Dto;
using Moq;
using Xunit;

namespace StudentManagement.Test
{
    public class EnrollStudentTests
    {
        Mock<IStudentCrudService> _studentCrudServiceMock;
        Mock<ITeacherRepository> _teacherRepositoryMock;

        [Fact]
        public void Enroll_Return_Ok()
        {
            // arrange
            _studentCrudServiceMock = new Mock<IStudentCrudService>();
            _teacherRepositoryMock = new Mock<ITeacherRepository>();

            
            var expectedPrice = 1100m;

            _studentCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Student
            {
                Id = Guid.NewGuid(),
                Name = "Ivan", 
                Age = 20,
                BasePrice = 1200m
            });

            _teacherRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Teacher
            {
                Id = Guid.NewGuid(),
                Email = "s@uni.bg",
                Discount = 100,
                Name = "Prof. Simeonov" 
            });

            var enrollService = new BL.Services.EnrollmentService(_studentCrudServiceMock.Object, _teacherRepositoryMock.Object);

            // act
            var result = enrollService.Enroll(Guid.NewGuid(), Guid.NewGuid());

            // assert
            Assert.NotNull(result);
            Assert.Equal(expectedPrice, result.Price);
        }

        [Fact]
        public void Enroll_When_Teacher_Missing()
        {
            // arrange
            _studentCrudServiceMock = new Mock<IStudentCrudService>();
            _teacherRepositoryMock = new Mock<ITeacherRepository>();

            _studentCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Models.Dto.Student
            {
                Id = Guid.NewGuid(),
                Name = "Maria", 
                Age = 22,
                BasePrice = 1200m
            });

            _teacherRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns((Teacher)null);

            var enrollService = new BL.Services.EnrollmentService(_studentCrudServiceMock.Object, _teacherRepositoryMock.Object);

            // act + assert
            var ex = Assert.Throws<ArgumentException>(() => enrollService.Enroll(Guid.NewGuid(), Guid.NewGuid()));
        }
    }
}