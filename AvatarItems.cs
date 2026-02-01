using System.IO;
using System.Reflection;

namespace AvatarItemsDLL
{
    public static class AvatarItems
    {
        public static string GetJson()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "AvatarItemsDLL.Clothing.json";

            using Stream stream = assembly.GetManifestResourceStream(resourceName);
            using StreamReader reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
