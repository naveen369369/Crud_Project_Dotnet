using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using User.DTOs;
using User.Interfaces;

namespace User.Pages
{
    public partial class Home
    {
        private string? username, email, password;

        // Store API response
        private DetailsDto users = new();

        [Inject]
        public IDetailService details { get; set; }


        public async Task add()
        {
            await jsRuntime.InvokeVoidAsync
            (
                "confirm",
                "Hello, World!"
            );
        }

        // Make async
        private async Task AddUserDetails()
        {
            var detail = new DetailsDto
            {
                UserName = username,
                Email = email,
                Password = password
            };

            // Use await instead of .Result
            users = await details.AddDetails(detail);

            StateHasChanged();
        }
    }
}