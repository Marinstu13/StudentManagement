using StudentManagement.BL.Interfaces;
using StudentManagement.Models.Dto;
using StudentManagement.Models.Requests;
using FluentValidation;
using FluentValidattion.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using System;

namespace StudentManagement.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentCrudService _studentCrudService;
        private readonly IMapper _mapper;
        private IValidator<AddStudentRequest> _validator;

        public StudentsController(
            IStudentCrudService studentCrudService,
            IMapper mapper,
            IValidator<AddStudentRequest> validator)
        {
            _studentCrudService = studentCrudService;
            _mapper = mapper;
            _validator = validator;
        }

        [HttpDelete]
        public IActionResult DeleteStudent(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }
            var student = _studentCrudService.GetById(id);
            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }
            _studentCrudService.DeleteStudent(id);
            return Ok();
        }

        [HttpGet(nameof(GetById))]
        public IActionResult GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var student = _studentCrudService.GetById(id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            return Ok(student);
        }

        [HttpGet(nameof(GetAll))]
        public IActionResult GetAll()
        {
            var students = _studentCrudService.GetAllStudents();
            return Ok(students);
        }

        [HttpPost]
        public IActionResult AddStudent([FromBody] AddStudentRequest? studentRequest)
        {
            if (studentRequest == null)
            {
                return BadRequest("Student data is null.");
            }

            var result = _validator.Validate(studentRequest);

            if (!result.IsValid)
            {
                return BadRequest(result.Errors);
            }

            var student = _mapper.Map<Student>(studentRequest);

            _studentCrudService.AddStudent(student);

            return Ok();
        }
    }
}