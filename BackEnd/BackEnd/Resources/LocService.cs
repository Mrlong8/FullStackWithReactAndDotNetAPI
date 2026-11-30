using Microsoft.Extensions.Localization;
using System.Reflection;

namespace BackEnd.Resources
{
    public class LocService
    {
        private readonly IStringLocalizer _localizer;

        // Khởi tạo và trỏ thẳng vào bộ từ điển dùng chung SharedResource
        public LocService(IStringLocalizerFactory factory)
        {
            var type = typeof(SharedResource);
            var assemblyName = new AssemblyName(type.GetTypeInfo().Assembly.FullName!);
            _localizer = factory.Create("SharedResource", assemblyName.Name!);
        }

        // Lấy chuỗi văn bản đã dịch theo key và ngôn ngữ của request hiện tại
        public LocalizedString GetLocalizedHtmlString(string key)
        {
            return _localizer[key];
        }
    }
}
