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
            app.MapPost("/upload", async (IFormFile file) =>
            {
                if (file.Length == 0)
                    return Results.BadRequest("Пустой файл");

                var uploadsPath = Path.Combine(builder.Environment.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsPath); // создаст папку, если её ещё нет

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Results.Ok(new { url = $"/uploads/{fileName}" });
            }).DisableAntiforgery();

            app.Run();
        }
    }
}
