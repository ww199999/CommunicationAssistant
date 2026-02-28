using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CommunicationAssistantApp
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddSwaggerGen();
            services.AddMemoryCache();
            var a = services.AddControllers();
            a.AddControllersAsServices();

        }

        public void Configure(IApplicationBuilder app)
        {
           // app.UseSwagger();
            //app.UseSwaggerUI();
            app.UseRouting();
            app.UseEndpoints(routes =>
            {
                routes.MapControllers();
            });
            
        }

        public void ConfigureContainer(IContainer container)
        {

        }
    }
    public class HomeController
    {

        private MainModel mainModel;

        public HomeController(MainModel mainModel)
        {
            this.mainModel = mainModel;
        }
        [HttpGet("/")]
        public string Get() => mainModel.GetType().Name;
    }
}
