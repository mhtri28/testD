using Microsoft.AspNetCore.Components.Forms;

namespace BlazorDotNet.Services.External
{
    public interface IExternalService
    {
        Task<(string Url, string? Message)> UploadImage(IBrowserFile file);
    }
}