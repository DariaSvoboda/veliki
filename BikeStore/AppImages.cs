using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeStore
{

    public static class AppImages
    {
        public static string ResourcesFolder => Path.Combine(Application.StartupPath, "Resources");
        public static string ImagesFolder => Path.Combine(Application.StartupPath, "Images");

        public static Image LoadResource(string fileName)
        {
            return LoadFromFile(Path.Combine(ResourcesFolder, fileName));
        }


        public static Image LoadProductPhoto(string fileName)
        {
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                Image photo = LoadFromFile(Path.Combine(ImagesFolder, fileName));
                if (photo != null)
                {
                    return photo;
                }
            }

            return LoadResource("picture.png");
        }

      
        private static Image LoadFromFile(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (Image original = Image.FromStream(stream))
            {
                return new Bitmap(original);
            }
        }
    }
}