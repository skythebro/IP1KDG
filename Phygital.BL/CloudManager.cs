using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Configuration;
using Phygital.DAL;
using Phygital.Domain.Util;


namespace Phygital.BL
{
    public class CloudManager : ICloudManager
    {
        private readonly string _projectId;
        private readonly string _bucketName;
        private readonly IMediaRepository _mediaRepository;

        public CloudManager(IConfiguration configuration, IMediaRepository mediaRepository)
        {
            _projectId = configuration["GCloud:ProjectId"];
            _bucketName = configuration["GCloud:Storage:BucketName"];
            _mediaRepository = mediaRepository;
        }
        public string UploadFileToBucket(MemoryStream memoryStream, string objectName, string contentType)
        {
            var client = StorageClient.Create();
            var filename = objectName + DateTime.Now.ToLongTimeString();
            var storageObject = client.UploadObject(_bucketName, filename, contentType, memoryStream);
            return storageObject.MediaLink;
        }

        public void StoreMediaLink(string mediaLink)
        {
            _mediaRepository.CreateMedia(new Media()
            {
                Source = mediaLink
            });
        }
    }
}