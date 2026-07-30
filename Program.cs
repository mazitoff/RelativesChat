namespace RelativesChat
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSignalR(); // добавляем сервисы SignalR в DI-контейнер

            var app = builder.Build();

            app.UseDefaultFiles();  // чтобы "/" автоматически искал index.html
            app.UseStaticFiles();   // разрешаем отдавать файлы из wwwroot

            app.MapHub<ChatHub>("/chathub"); // публикуем Hub по адресу /chatHub

            app.Run();
        }
    }
}
