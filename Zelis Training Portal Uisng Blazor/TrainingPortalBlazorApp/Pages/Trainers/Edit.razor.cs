using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages.Trainers
{
    [Authorize]
    public partial class Edit
    {

        [Parameter]
        public int TId { get; set; }
        public Trainer Trainer { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainerAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainer = await client.GetFromJsonAsync<Trainer>($"{TId}");
        }
        private async Task UpdateTrainer()
        {
            await client.PutAsJsonAsync<Trainer>($"{TId}", Trainer);
            Navigation.NavigateTo("/trainers");
        }
    }
}
