using Microsoft.AspNetCore.Components;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages
{
    public partial class Home
    {
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //employees = employeeRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("AuthAPI");
            string username = "sai@zelis.com";
            string role = "Admin";
            string secretkey = "im saicharan greater than james bond 0007";
            string token = await client.GetStringAsync($"{username}/{role}/{secretkey}");
            await Session.SetToken(token);
        }
    }
}
