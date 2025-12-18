using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace AppLib.Lib
{

   public class LibBaseUrl
   {
      static public IConfigurationRoot Configuration { get; set; }

      public LibBaseUrl()
      {
         var app = "appsettings.json";

         var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(app);

         Configuration = builder.Build();
      }


      public string getBaseUrl()
      {
         return Configuration["BaseUrl"];
      }


      public string getApiUrl()
      {
         return Configuration["ApiLoginUrl"];
      }


      public string getPortUrl()
      {
         return Configuration["Urls"];
      }


      public string getReportServiceUrl()
      {
         return Configuration["ReportServiceUrl"];
      }


      public string getDB_SHEConnectionString()
      {
         return Configuration["DB_SHEConnection"];
      }

      public string getReportUrl()
      {
         return Configuration["ReportUrl"];
      }

   }
}