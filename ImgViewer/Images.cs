// --------------------------------
// Copyright 2020 Anthony van Leeuwen
//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at

//       http://www.apache.org/licenses/LICENSE-2.0

//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace imgViewer
{
    /// <summary>
    /// Extension methods for Image
    /// </summary>
    public static class ImageExtension
    {
        /// <summary>
        /// Fits an image to the size of a picturebox
        /// </summary>
        /// <param name="image">
        /// image to be fit
        /// </param>
        /// <param name="pictureBox">
        /// picturebox in that the image should fit
        /// </param>
        /// <returns>
        /// fitted image
        /// </returns>
        /// <remarks>
        /// Although the picturebox has the SizeMode-property that offers
        /// the same functionality an OutOfMemory-Exception is thrown
        /// when assigning images to a picturebox several times.
        /// AFAIK the SizeMode is designed for assigning an image to
        /// picturebox only once.
        /// </remarks>
        public static Image Fit2PictureBox(this Image image, Control pictureBox)     // public static Image Fit2PictureBox(this Image image, PictureBox picBox)
        {
            Bitmap bmp = null;
            Graphics g;

            // Scale:
            double scaleX = (double)image.Width / pictureBox.Width;
            double scaleY = (double)image.Height / pictureBox.Height;
            double scale = scaleX < scaleY ? scaleY : scaleX;

            // Create new bitmap:
            bmp = new Bitmap(
                (int)((double)image.Width / scale),
                (int)((double)image.Height / scale),
                PixelFormat.Format32bppArgb);

            // Set resolution of the new image:
            bmp.SetResolution(
                image.HorizontalResolution,
                image.VerticalResolution);

            // Create graphics:
            g = Graphics.FromImage(bmp);

            // Set interpolation mode:
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Draw the new image:
            g.DrawImage(
                image,
                new Rectangle(0, 0, bmp.Width, bmp.Height),
                new Rectangle(0, 0, image.Width, image.Height),
                GraphicsUnit.Pixel);

            // Release the resources of the graphics:
            g.Dispose();

            // Release the resources of the original image:
            image.Dispose();

            return bmp;
        }

        /// <summary>
        /// cropImage crops the image img to the area defined by the rectangle cropArea.
        /// </summary>
        /// <param name="image">Name of image in picturebox.</param>
        /// <param name="cropArea">A rectangle defining the cropped area of the image.</param>
        /// <returns>Returns an image.</returns>
        public static Image CropImage(this Image image, Rectangle cropArea)
        {
            Bitmap bmpImage = new Bitmap(image);

            // check for no selection
            if (cropArea.IsEmpty)
            {
                return bmpImage;
            }

            try
            {
                Bitmap bmpCrop = bmpImage.Clone(cropArea, bmpImage.PixelFormat);
                return bmpCrop;
            }
            catch (Exception)
            {
                MessageBox.Show("ImageViewer: Crop Error Encountered", "ImageViewer Exception:", MessageBoxButtons.OK, MessageBoxIcon.None);
                return bmpImage;
            }
            finally
            {
                bmpImage.Dispose();
            }
        }

        /// <summary>
        /// getEncoderInfo returns ImageCodecInfo object for the given mimeType.
        /// </summary>
        /// <param name="mimeType">The mimeType for a jpeg image is "image/jpeg"</param>
        /// <returns>Returns an ImageCodecInfo object.</returns>
        public static ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec
            for (int i = 0; i < codecs.Length; i++)
            {
                if (codecs[i].MimeType == mimeType)
                {
                    return codecs[i];
                }
            }

            return null;
        }
    }
}