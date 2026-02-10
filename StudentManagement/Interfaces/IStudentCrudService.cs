using System;
using System.Collections.Generic;
using StudentManagement.Models.Dto; 
namespace StudentManagement.BL.Interfaces
{
    public interface IStudentCrudService
    {
       
        void AddStudent(Student student);

        
        void DeleteStudent(Guid id);

        
        List<Student> GetAllStudents();

        
        Student? GetById(Guid id);
    }
}