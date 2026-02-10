using StudentManagement.BL.Interfaces;
using StudentManagement.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentManagement.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddBusinessLayer(this IServiceCollection services)
        {
            services.AddSingleton<IStudentCrudService, StudentCrudService>();
            services.AddSingleton<IEnrollStudent, EnrollmentService>();

            return services;
        }
    }
}