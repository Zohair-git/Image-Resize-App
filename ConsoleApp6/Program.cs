using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Source and destination folders
            string sourceFolder = @"Orignal Image Path";           // Original images
            string destinationFolder = @"Resize image path"; // Resized images

            if (!Directory.Exists(sourceFolder))
            {
                Console.WriteLine("Source folder does not exist!");
                return;
            }

            Directory.CreateDirectory(destinationFolder);

            // Get all files from source
            string[] imageFiles = Directory.GetFiles(sourceFolder, "*.*", SearchOption.AllDirectories);
            int processed = 0;

            foreach (string filePath in imageFiles)
            {
                try
                {
                    if (!IsImageFile(filePath))
                        continue;

                    using (System.Drawing.Image original = System.Drawing.Image.FromFile(filePath))
                    {
                        // Get EXIF orientation and rotate/flip the image accordingly
                        int orientation = GetExifOrientation(original);
                        RotateFlipImage(original, orientation);

                        int newWidth, newHeight;
                        GetNewDimensions(original.Width, original.Height, 1000, out newWidth, out newHeight);

                        using (Bitmap resized = new Bitmap(newWidth, newHeight))
                        {
                            using (Graphics g = Graphics.FromImage(resized))
                            {
                                g.CompositingQuality = CompositingQuality.HighQuality;
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.SmoothingMode = SmoothingMode.HighQuality;

                                g.DrawImage(original, 0, 0, newWidth, newHeight);
                            }

                            // Keep same file extension and folder structure
                            string relativePath = GetRelativePath(sourceFolder, filePath);
                            string destPath = Path.Combine(destinationFolder, relativePath);
                            Directory.CreateDirectory(Path.GetDirectoryName(destPath));

                            ImageFormat format = GetImageFormat(filePath);
                            resized.Save(destPath, format);
                        }
                    }
                    processed++;
                    ///if (processed % 100 == 0)
                        Console.WriteLine($"{processed} images processed...");
                    Console.Out.Flush(); // Force output to appear immediately
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {filePath}: {ex.Message}");
                }
            }

            Console.WriteLine("All images processed successfully!");
        }

        static bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif" || ext == ".tiff" || ext == ".webp";
        }

        static ImageFormat GetImageFormat(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            if (ext == ".png")
                return ImageFormat.Png;
            else if (ext == ".bmp")
                return ImageFormat.Bmp;
            else if (ext == ".gif")
                return ImageFormat.Gif;
            else if (ext == ".tiff")
                return ImageFormat.Tiff;
            else if (ext == ".jpeg" || ext == ".jpg")
                return ImageFormat.Jpeg;
            else
                return ImageFormat.Jpeg; // default
        }



        static string GetRelativePath(string basePath, string fullPath)
        {
            Uri baseUri = new Uri(AppendDirectorySeparatorChar(basePath));
            Uri fullUri = new Uri(fullPath);
            Uri relativeUri = baseUri.MakeRelativeUri(fullUri);
            return Uri.UnescapeDataString(relativeUri.ToString().Replace('/', Path.DirectorySeparatorChar));
        }

        static string AppendDirectorySeparatorChar(string path)
        {
            if (!path.EndsWith(Path.DirectorySeparatorChar.ToString()))
                return path + Path.DirectorySeparatorChar;
            return path;
        }

        static void GetNewDimensions(int width, int height, int maxLength, out int newWidth, out int newHeight)
        {
            if (width <= maxLength && height <= maxLength)
            {
                newWidth = width;
                newHeight = height;
                return;
            }

            if (width > height)
            {
                newWidth = maxLength;
                newHeight = (int)((double)height / width * maxLength);
            }
            else
            {
                newHeight = maxLength;
                newWidth = (int)((double)width / height * maxLength);
            }
        }
        static int GetExifOrientation(System.Drawing.Image img)
        {
            const int orientationId = 0x0112;
            try
            {
                if (img.PropertyIdList.Contains(orientationId))
                {
                    var prop = img.GetPropertyItem(orientationId);
                    return prop.Value[0];
                }
            }
            catch
            {
                // ignore errors
            }
            return 1; // Normal orientation if missing
        }

        static void RotateFlipImage(System.Drawing.Image img, int orientation)
        {
            switch (orientation)
            {
                case 2:
                    img.RotateFlip(RotateFlipType.RotateNoneFlipX);
                    break;
                case 3:
                    img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    break;
                case 4:
                    img.RotateFlip(RotateFlipType.Rotate180FlipX);
                    break;
                case 5:
                    img.RotateFlip(RotateFlipType.Rotate90FlipX);
                    break;
                case 6:
                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;
                case 7:
                    img.RotateFlip(RotateFlipType.Rotate270FlipX);
                    break;
                case 8:
                    img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    break;
                default:
                    break; // orientation 1 = normal
            }
        }


    }
}
