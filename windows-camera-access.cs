// Example: Windows camera access using Windows.Media.Capture
// Note: This sample targets UWP/WinUI where Windows Runtime APIs are available.
// Required capabilities in Package.appxmanifest:
//   <DeviceCapability Name="webcam" />
//   <uap:Capability Name="picturesLibrary" />

using System;
using System.Threading.Tasks;
using Windows.Media.Capture;
using Windows.Media.MediaProperties;
using Windows.Storage;

namespace CameraSample
{
    public class CameraCapture
    {
        public async Task<StorageFile> CapturePhotoAsync()
        {
            var capture = new MediaCapture();

            try
            {
                // Initialize camera
                await capture.InitializeAsync();

                // Create a uniquely named JPEG file in the Pictures library
                var fileName = $"photo_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.jpg";
                StorageFile file = await KnownFolders.PicturesLibrary
                    .CreateFileAsync(fileName, CreationCollisionOption.GenerateUniqueName);

                // Set JPEG encoding and capture the photo
                ImageEncodingProperties imageProperties = ImageEncodingProperties.CreateJpeg();
                await capture.CapturePhotoToStorageFileAsync(imageProperties, file);

                return file;
            }
            finally
            {
                // Release the camera and its native resources, including on failure
                capture.Dispose();
            }
        }
    }
}
