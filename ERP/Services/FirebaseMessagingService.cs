using Azure;
using ERP.Models;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using Google.Cloud.PubSub.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.JSInterop.Implementation;

namespace ERP.Services
{
    public class FirebaseMessagingService
    { 

        private readonly IConfiguration _configuration;


        public FirebaseMessagingService(IConfiguration configuration)
        {
            IConfigurationSection firebaseConfigSection = configuration.GetSection("firebaseConfig");
            JsonCredentialParameters GoogleCredentialObj = new JsonCredentialParameters();

            string ProjectID = firebaseConfigSection["project_id"];
            GoogleCredentialObj.Type = firebaseConfigSection["type"];
            GoogleCredentialObj.ProjectId = ProjectID;
            GoogleCredentialObj.PrivateKeyId = firebaseConfigSection["private_key_id"]; ;
            GoogleCredentialObj.PrivateKey = firebaseConfigSection["private_key"];
            GoogleCredentialObj.ClientEmail = firebaseConfigSection["client_email"];
            GoogleCredentialObj.ClientId = firebaseConfigSection["client_id"]; ;
            GoogleCredentialObj.TokenUrl = firebaseConfigSection["token_uri"];

            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromJsonParameters(GoogleCredentialObj),
            });
        } 
    }
}
 
