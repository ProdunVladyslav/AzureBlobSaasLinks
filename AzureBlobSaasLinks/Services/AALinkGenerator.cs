using Azure.Storage.Blobs;

namespace AzureBlobSaasLinks.Services
{
    public static class AALinkGenerator
    {
        public static string GenerateLink(string blobName)
        {
            var connectionString = "DefaultEndpointsProtocol=https;AccountName=storrrageee;AccountKey=bfRBo3pdutQrrGjzK2yh4/Mf/rl01+nZjuVRKDZZ3U22WXJNMyL1zjQsVJ2PdXayhy96MQQzi4r5+AStQvokRA==;EndpointSuffix=core.windows.net";

            // Name of container and blob name located inside the container. The blob name is the name of the file you want to upload or download.
            var containerName = "container-for-memes";
            // log everything in the container

            var blobServiceClient = new BlobServiceClient(connectionString);

            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Genration SAS Token for the blob

            var blobServiceClient2 = containerClient.GetBlobClient("Запис екрана 2026-03-15 о 12.02.49.mp4");

            var blobSasBuilder = new Azure.Storage.Sas.BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = "Запис екрана 2026-03-15 о 12.02.49.mp4",
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(15)
            };

            blobSasBuilder.SetPermissions(Azure.Storage.Sas.BlobSasPermissions.Read);

            var link = blobServiceClient2.GenerateSasUri(blobSasBuilder);
            Console.WriteLine($"SAS URL: {link}");
            return link.ToString();
        }
    }
}
