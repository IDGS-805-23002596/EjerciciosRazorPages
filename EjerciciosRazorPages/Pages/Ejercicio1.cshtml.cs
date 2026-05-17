using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class Ejercicio1Model : PageModel
    {
        [BindProperty]
        public decimal peso { get; set; } = default;
        [BindProperty]
        public decimal altura { get; set; } = default;

        public decimal imc;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (altura > 0 && peso > 0)
            {
                decimal alturaEnMetros = altura / 100m;
                imc = Math.Round(peso / (alturaEnMetros * alturaEnMetros), 2);
                ModelState.Clear();
            }
            else
            {
                ModelState.AddModelError("", "Los datos deben ser mayores a 0");
            }
        }
    }
}
