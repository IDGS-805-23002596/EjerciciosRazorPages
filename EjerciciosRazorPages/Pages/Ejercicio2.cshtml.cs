using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace EjerciciosRazorPages.Pages
{
    public class Ejercicio2Model : PageModel
    {
        [BindProperty]
        public string cadenaCodificar { get; set; } = "";
        [BindProperty]
        public string cadenaDecodificar { get; set; } = "";
        [BindProperty]
        public int nPosicionC { get; set; } = default;
        [BindProperty]
        public int nPosicionD { get; set; } = default;
        [BindProperty]
        public string? error { get; set; }

        public string codificado;
        public string decodificado;


        public void OnGet()
        {
        }

        public void OnPostCodificar()
        {
            if (!string.IsNullOrEmpty(cadenaCodificar) && nPosicionC > 0)
            {
                foreach (char letra in cadenaCodificar)
                {
                    char letraCodificada = (char)(letra + nPosicionC);
                    if ((char.IsLower(letra) && letraCodificada > 'z') || (char.IsUpper(letra) && letraCodificada > 'Z'))
                    {
                        letraCodificada = (char)(letraCodificada - 26);
                    }
                    codificado += letraCodificada;
                }
                ModelState.Clear();
            }
            else
            {
                ModelState.AddModelError("error", "Error, Revisa los datos enviados");
            }
        }

        public void OnPostDecodificar()
        {
            if (!string.IsNullOrEmpty(cadenaDecodificar) && nPosicionD > 0)
            {
                foreach (char letra in cadenaDecodificar)
                {
                    char letraCodificada = (char)(letra - nPosicionD);
                    if ((char.IsLower(letra) && letraCodificada > 'z') || (char.IsUpper(letra) && letraCodificada > 'Z'))
                    {
                        letraCodificada = (char)(letraCodificada + 26);
                    }
                    decodificado += letraCodificada;
                }
                ModelState.Clear();
            }
            else
            {
                ModelState.AddModelError("", "Error, Revisa los datos enviados");
            }
        }
    }
}
