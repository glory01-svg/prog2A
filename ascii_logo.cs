using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace assignment
    
{
    public class ascii_logo
    {
       
       

        public ascii_logo()
        {
            asci();
        }
        private void asci()
        {
            string path = string.Empty;
            //auto get the full path
            string fullpath = AppDomain.CurrentDomain.BaseDirectory;
            //now combine the path
            path = fullpath.Replace(@"bin\Debug\", "mylogo.jpeg");

            Bitmap image = new Bitmap(path);

            // Resize for better console fit
            int width = 120;
            int height = 70; //(image.Height * width) / image.Width;
            Bitmap resized = new Bitmap(image, new Size(width, height));

            // Default color , you can set yours before this line
            Console.ForegroundColor = ConsoleColor.Red;
            string asciiChars = "@#S%?*+;:,. ";

            //start by the height
            for (int y = 0; y < resized.Height; y++)
            {
                //then width
                for (int x = 0; x < resized.Width; x++)
                {
                    //color the pixel on x and y
                    Color pixel = resized.GetPixel(x, y);

                    // Convert to grayscale
                    int gray = (pixel.R + pixel.G + pixel.B) / 3;

                    // Map grayscale to ASCII
                    int index = gray < 128 ? 2 : gray < 200 ? 1 : 0;

                    Console.Write(asciiChars[index]);
                }
                Console.WriteLine();
            }

        }
    }
}