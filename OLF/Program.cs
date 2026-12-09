using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace OLF;

internal class Program
{
    private static void Main(string[] args)
    {
        string storePath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        Console.WriteLine("Store path is " + storePath);
        DataParserHelper.RunDataParse(storePath, args[0].Split('|'));

        string rootJson = File.ReadAllText(Path.Combine(storePath, "root.json"));
        byte[] rootBuffer = Encoding.UTF8.GetBytes(rootJson);

        string[] hostArgs = new string[args.Length - 1];
        args.AsSpan(1).CopyTo(hostArgs);

        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions
        {
            Args = hostArgs
        });

        WebApplication app = builder.Build();
        app.UseStaticFiles();
        app.MapGet("/api/root", async (HttpContext context) =>
        {
            context.Response.ContentType = "application/json";
            await context.Response.BodyWriter.WriteAsync(rootBuffer, context.RequestAborted);
        });
        app.MapFallbackToFile("index.html");
        app.Run();
    }
}
