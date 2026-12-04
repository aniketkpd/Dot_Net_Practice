using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Page2Model : PageModel
    {
        //We are adding properties here and bind them to UI

        [BindProperty]
        public string? Name { get; set; }

        [BindProperty]
        public string? Email { get; set; }

        public string? Message { get; set; }




        public void OnGet()
        {
            Name = "Aniket";
            Email = "abc@example.com";
        }

        public void OnPost()
        {
            Message = $"Name : {Name} , Email : {Email}";
        }
    }
}
