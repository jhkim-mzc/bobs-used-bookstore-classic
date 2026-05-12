using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Bookstore.Domain;
using Microsoft.Extensions.Configuration;

namespace Bookstore.Data.FileServices
{
    public class S3FileService : IFileService
    {
        private readonly TransferUtility transferUtility;
        private readonly IConfiguration configuration;

        public S3FileService(IAmazonS3 s3Client, IConfiguration configuration)
        {
            transferUtility = new TransferUtility(s3Client);
            this.configuration = configuration;
        }

        public async Task DeleteAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;

            var bucketName = configuration["Files:BucketName"] ?? configuration["Files/BucketName"] ?? string.Empty;
            var request = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = Path.GetFileName(filePath)
            };

            await transferUtility.S3Client.DeleteObjectAsync(request);
        }

        public async Task<string> SaveAsync(Stream contents, string filename)
        {
            if (contents == null) return string.Empty;

            var bucketName = configuration["Files:BucketName"] ?? configuration["Files/BucketName"] ?? string.Empty;
            var uniqueFilename = $"{Path.GetFileNameWithoutExtension(Path.GetRandomFileName())}{Path.GetExtension(filename)}";
            var cloudFrontDomain = configuration["Files:CloudFrontDomain"] ?? configuration["Files/CloudFrontDomain"] ?? string.Empty;

            var request = new TransferUtilityUploadRequest
            {
                BucketName = bucketName,
                InputStream = contents,
                Key = uniqueFilename
            };

            await transferUtility.UploadAsync(request);

            return $"{cloudFrontDomain}/{uniqueFilename}";
        }
    }
}
