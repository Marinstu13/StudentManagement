using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using StudentManagement.DL.Interfaces;
using StudentManagement.DL.Repositories;
using StudentManagement.Models.Configurations;
using System.Text.Json;

namespace StudentManagement.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddDataLayer(this IServiceCollection services, IConfiguration configs)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            // Register data layer services here
            services
                .AddConfigurations(configs) 
                .AddSingleton<IStudentRepository, StudentMongoRepository>()
                .AddSingleton<ITeacherRepository, TeacherLocalRepository>();

            return services;
        }

        private static IServiceCollection
           AddConfigurations(this IServiceCollection services, IConfiguration configs)
        {
            //Register data layer services here
            services.Configure<MongoDbConfiguration>(configs.GetSection(nameof(MongoDbConfiguration)));

            return services;
        }
    }
}