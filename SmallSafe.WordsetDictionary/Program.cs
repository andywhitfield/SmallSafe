using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmallSafe.WordsetDictionary;

try
{
    var host = Host
        .CreateDefaultBuilder(args)
        .ConfigureServices(services => services.AddTransient<WordsetDictProcessor>())
        .ConfigureLogging(builder => builder.AddSimpleConsole(opt =>
        {
            opt.SingleLine = true;
            opt.TimestampFormat = "[HH:mm:ss] ";
        }))
        .Build();

    await host.Services.GetRequiredService<WordsetDictProcessor>().ProcessDictionaryFileAsync(
        args.Length == 0 ? null : args[0], args.Length < 2 ? null : args[1]);
}
catch (Exception ex)
{
    Console.WriteLine($"Application error, exiting! {ex}");
    Environment.Exit(1);
}
