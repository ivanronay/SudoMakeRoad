using MessagePack;
using Sudo_Make_Road.Model;
using System.IO;

namespace Sudo_Make_Road.Persistence
{
    public static class FileLoader
    {
        private static MessagePackSerializerOptions _options = MessagePackSerializerOptions.Standard.WithResolver(MessagePack.Resolvers.TypelessContractlessStandardResolver.Instance);
        public static void SaveModel(GameModel model, string fullpath)
        {
            byte[] bytes = MessagePackSerializer.Serialize(model);
            File.WriteAllBytes(fullpath, bytes);
        }

        public static GameModel? LoadModel(string fullpath)
        {
            fullpath = Path.GetFullPath(fullpath);
            byte[] bytes = File.ReadAllBytes(fullpath);
            var model = MessagePackSerializer.Deserialize<GameModel>(bytes);
            model.GameLoaded();
            return model;
        }
    }
}
