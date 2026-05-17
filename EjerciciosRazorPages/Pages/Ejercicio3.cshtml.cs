using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class Ejercicio3Model : PageModel
    {
        [BindProperty]
        public decimal? variableA { get; set; }
        [BindProperty]
        public decimal? variableB { get; set; }
        [BindProperty]
        public decimal? variableX { get; set; }
        [BindProperty]
        public decimal? variableY { get; set; }
        [BindProperty]
        public short? variableN { get; set; }

        public decimal result { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if ((variableA, variableB, variableN, variableX, variableY) is (not null, not null, not null, not null, not null))
            {
                decimal sumaTotal = 0;
                int n = (int)variableN;
                for (int k = 0; k <= n; k++)
                {
                    decimal coeficiente = Factorial(n) / (Factorial(k) * Factorial(n - k));
                    decimal parteA = (decimal)Math.Pow((double)(variableA * variableX), n - k);
                    decimal parteB = (decimal)Math.Pow((double)(variableB * variableY), k);
                    sumaTotal += coeficiente * parteA * parteB;
                }

                result = sumaTotal;
                ModelState.Clear();
            }
            else
            {
                ModelState.AddModelError("", "Error, Envía todos los datos completos");
            }
        }

        private decimal Factorial(decimal n)
        {
            decimal res = 1;
            for (int i = 1; i <= (int)n; i++) res *= i;
            return res;
        }
    }
}
