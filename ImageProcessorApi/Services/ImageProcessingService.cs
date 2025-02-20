using OpenCvSharp;
using System.IO;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using CvSize = OpenCvSharp.Size;
using CvPoint = OpenCvSharp.Point;

namespace ImageProcessorApi.Services;
public class ImageProcessingService
{
    public byte[] ProcessImage(byte[] imageBytes)
    {
        try
        {
            // Load the image from bytes.
            using (var ms = new MemoryStream(imageBytes))
            {
                using (var bitmap = new Bitmap(ms))
                {
                    // Convert System.Drawing.Bitmap to OpenCV Mat
                    using (var src = new Mat(bitmap.Height, bitmap.Width, MatType.CV_8UC3))
                    {
                        BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
                        try
                        {
                            unsafe
                            {
                                byte* pPixels = (byte*)bitmapData.Scan0.ToPointer();
                                // Copy bitmap data to Mat
                                for (int y = 0; y < bitmap.Height; y++)
                                {
                                    byte* row = pPixels + (y * bitmapData.Stride);
                                    for (int x = 0; x < bitmap.Width; x++)
                                    {
                                        int b = row[x * 3];
                                        int g = row[x * 3 + 1];
                                        int r = row[x * 3 + 2];

                                        src.Set(y, x, new Vec3b((byte)b, (byte)g, (byte)r));
                                    }
                                }

                            }
                            bitmap.UnlockBits(bitmapData);

                            // Convert to grayscale
                            Mat gray = new Mat();
                            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

                            // Apply Gaussian blur to reduce noise
                            Cv2.GaussianBlur(gray, gray, new CvSize(17, 17), 0);

                            // Apply adaptive thresholding
                            Mat dst = new Mat();    
                            Cv2.AdaptiveThreshold(gray, dst, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 19, 6);
                            Mat edges = new Mat();
                            Cv2.Canny(dst, edges, 50, 150); // Adjust thresholds

                            // 3. Hough Circle Transform
                            double dp = 1;                  // Inverse ratio of accumulator resolution to image resolution
                            double minDist = src.Rows / 8;     // Minimum distance between circle centers
                            int param1 = 50;                // Canny edge detection upper threshold (if applicable)
                            int param2 = 30;                // Circle center detection threshold
                            int minRadius = 500;                // Minimum radius
                            int maxRadius = 0;                 // Maximum radius (0 = no limit)

                            CircleSegment[] circles = Cv2.HoughCircles(
                                edges, HoughModes.Gradient, dp, minDist,
                                param1, param2, minRadius, maxRadius
                            );

                            if (circles != null && circles.Length > 0)
                            {
                                string resultsString = $"Success Detected!";
                                Console.WriteLine(resultsString);
                            }
                            return edges.ToBytes(".jpg");

                            // Detect circles using Hough Circle Transform
                            /*CircleSegment[] circles = Cv2.HoughCircles(
                                dst,
                                HoughModes.Gradient,
                                1, // dp: Inverse ratio of the accumulator resolution to the image resolution.
                                20, // minDist: Minimum distance between the centers of the detected circles.
                                150, // param1: Upper threshold for the internal Canny edge detector.
                                30, // param2: Threshold for center detection.
                                300, // minRadius: Minimum circle radius.
                                400  // maxRadius: Maximum circle radius.
                            );

                            // Results
                            bool passFail = false;
                            double diameter = 0;
                            double ovality = 0;
                            string failCategory = "";
                            Mat resultImage = gray.Clone();

                            if (circles != null && circles.Length > 0)
                            {
                                CircleSegment bestCircle = circles[0];
                                // Find the "best" circle (e.g., largest)
                                foreach (CircleSegment circle in circles)
                                {
                                    if (circle.Radius > bestCircle.Radius)
                                    {
                                        bestCircle = circle;
                                    }
                                }

                                diameter = 2 * bestCircle.Radius;

                                //Estimate Ovality (simple ratio of max to min bounding rectangle)
                                Rect boundingBox = new Rect((int)(bestCircle.Center.X - bestCircle.Radius),
                                                            (int)(bestCircle.Center.Y - bestCircle.Radius),
                                                            (int)(2 * bestCircle.Radius), (int)(2 * bestCircle.Radius));
                                ovality = (double)boundingBox.Width / boundingBox.Height;

                                // Basic Pass/Fail Logic (Adjust Thresholds as needed)
                                if (ovality > 1.1 || ovality < 0.95 || diameter < 50 || diameter > 80) //Example thresholds
                                {
                                    passFail = false;
                                    failCategory = "Ovality or Diameter"; // Or more specific categories
                                    Cv2.Circle(resultImage, (CvPoint)bestCircle.Center, (int)bestCircle.Radius, Scalar.Red, 2);
                                }
                                else
                                {
                                    passFail = true;
                                    Cv2.Circle(resultImage, (CvPoint)bestCircle.Center, (int)bestCircle.Radius, Scalar.Green, 2);
                                }

                                //Draw the circle
                                Cv2.Circle(resultImage, (CvPoint)bestCircle.Center, (int)bestCircle.Radius, Scalar.Blue, 2); //Draw Circle
                            }
                            else
                            {
                                passFail = false;
                                failCategory = "No Circle Detected";
                                Cv2.PutText(resultImage, "No Circle Detected", new CvPoint(10, 30), HersheyFonts.HersheyPlain, 1.0, Scalar.Red, 1);
                            }


                            // Create a string with results
                            string resultsString = $"Pass/Fail: {passFail}\nDiameter: {diameter:F2}\nOvality: {ovality:F2}\nFail Category: {failCategory}";
                            Console.WriteLine(resultsString);
                            Cv2.PutText(resultImage, resultsString.Split('\n')[0], new CvPoint(10, 50), HersheyFonts.HersheyPlain, 1.0, Scalar.Black, 1);
                            Cv2.PutText(resultImage, resultsString.Split('\n')[1], new CvPoint(10, 80), HersheyFonts.HersheyPlain, 1.0, Scalar.Black, 1);
                            Cv2.PutText(resultImage, resultsString.Split('\n')[2], new CvPoint(10, 110), HersheyFonts.HersheyPlain, 1.0, Scalar.Black, 1);

                            // Convert the image back to byte array
                            return resultImage.ToBytes(".jpg"); // Or ".png", etc.*/
                        }
                        finally
                        {
                            //Removed Unlockbits because it was done before.
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing image: {ex.Message}");
            return null; // Or throw the exception, depending on your error handling strategy.
        }
    }
}