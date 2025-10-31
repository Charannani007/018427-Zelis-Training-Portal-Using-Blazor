using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages.Employees
{
    [Authorize]
    public partial class Create
    {
        public Employee Employee { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject]
        public ISession Session { get; set; }

        public string token { get; set; }
        protected override async Task OnInitializedAsync()
        {

            client = ClientFactory.CreateClient("EmployeeAPI");
            token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Employee = new Employee();

        }
        private async Task SaveEmployee()
        {
            await client.PostAsJsonAsync<Employee>($"{token}",Employee);
            Navigation.NavigateTo("/employees");
        }
    }
}
