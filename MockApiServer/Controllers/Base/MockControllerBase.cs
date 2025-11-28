using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MockApiServer.Models;
using System.Text.Json;

namespace MockApiServer.Controllers.Base
{
    public class MockControllerBase : ControllerBase
    {
        private readonly MockSettings _settings;

        public MockControllerBase(IOptions<MockSettings> settings)
        {
            _settings = settings.Value;
        }

        protected string GetControllerName()
        {
            var controllerType = GetType();
            var controllerName = controllerType.Name;
            if (controllerName.EndsWith("Controller"))
                controllerName = controllerName.Substring(0, controllerName.Length - 10);

            return controllerName;
        }

        protected string GetCurrentMethodName()
        {
            var actionDescriptor = ControllerContext.ActionDescriptor;
            var methodName = actionDescriptor.ActionName ?? "unknown";

            return methodName;
        }
        protected virtual string GetResponseFilePath(string? methodName = null)
        {
            if (string.IsNullOrEmpty(methodName))
            {
                var controllerName = GetControllerName();
                var currentMethodName = GetCurrentMethodName();
                methodName = $"{controllerName}_{currentMethodName}" ;
            }

            var fileName = $"{methodName}.json";

            return Path.Combine(_settings.ResponsesFolderPath, fileName);
        }

        protected IActionResult GetMockResponse(string? fileName = null)
        {
            try
            {
                var filePath = GetResponseFilePath(fileName);
                if (!System.IO.File.Exists(filePath))
                {
                    var defaultData = GetMockDefaultResponse(fileName);
                    SaveMockResponse(defaultData);
                }

                var jsonData = System.IO.File.ReadAllText(filePath);
                var data = JsonSerializer.Deserialize<object>(jsonData);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка чтения файла: {ex.Message}");
            }
        }

        protected virtual object GetMockDefaultResponse(string? methodName = null)
        {
            return $"Default response for {GetControllerName()}";
        }

        protected IActionResult SaveMockResponse(object data)
        {
            try
            {
                var filePath = GetResponseFilePath();

                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

                System.IO.File.WriteAllText(filePath, json);

                return Ok($"Файл {Path.GetFileName(filePath)} успешно обновлен");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при записи файла: {ex.Message}");
            }
        }
    }
}
