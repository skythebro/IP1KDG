namespace Phygital.BL
{
    public interface ICloudManager 
    {
        string UploadFileToBucket(MemoryStream memoryStream, string objectName, string contentType);
        void StoreMediaLink(string mediaLink);
    }
}