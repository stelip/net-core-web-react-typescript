
using IWeatherApi;
using WeatherOpenMeteoApi;
using Serilog;
using Helpers.Loggers;
using WeatherEmulatorApi;

namespace net_core_web_react_typescript.Server
{
    public class Program
    {


        public static void Main(string[] args)
        {
            var configuration = BuildConfiguration();
            Log.Logger = CreateSerilogLogger(configuration);

            ILoggerFactory loggerFactory = (ILoggerFactory)new LoggerFactory();
            ApplicationLogging.LoggerFactory = loggerFactory;

            var builder = WebApplication.CreateBuilder(args);


            var serviceHttpPort = configuration.GetValue<int>("Services:Ports:Http");
            var serviceHttpsPort = configuration.GetValue<int>("Services:Ports:Https");

            if((serviceHttpPort > 0 ) && (serviceHttpsPort > 0))
            {
                builder.WebHost.UseUrls($"http://localhost:{serviceHttpPort}", $"https://localhost:{serviceHttpsPort}");
            }


            // Add services to the container.

            builder.Services.AddLogging(logging =>
            {
                logging.AddSerilog(dispose: true);
            });

            builder.Services.AddHttpLogging(o => { });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHttpClient();
            //builder.Services.AddSingleton<IWeatherForcast, WeatherForcast>();

            builder.Services.AddSingleton<IWeatherForcast, WeatherForcastEmulator>();
            

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                        //.AllowCredentials();
                    });
            });

            var app = builder.Build();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseHttpLogging();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll");
            app.UseAuthorization();


            app.MapControllers();

            app.MapFallbackToFile("/index.html");

            app.Run();
        }

        private static Serilog.ILogger CreateSerilogLogger(IConfiguration configuration)
        {
            return new LoggerConfiguration()
                .WriteTo.Console()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();
        }

        public static IConfiguration BuildConfiguration()
        {
            var environmentName = GetEnvironmentName();

            var localEnv = $"appsettings.{environmentName}.json";

            Log.Information("Loading configuration from {cfg} from {dir} base {base}", localEnv, Directory.GetCurrentDirectory(), System.AppContext.BaseDirectory);

            var builder = new ConfigurationBuilder()
                //.SetBasePath(Directory.GetCurrentDirectory())
                .SetBasePath(System.AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", true, true)
                .AddJsonFile(localEnv, true, true)
                .AddEnvironmentVariables();

            return builder.Build();
        }

        public static string GetEnvironmentName()
        {
            return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "local";
        }
    }
}
