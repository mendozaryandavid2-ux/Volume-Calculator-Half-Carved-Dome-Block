using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Side { get; set; }

    [BindProperty]
    public double Radius { get; set; }

    public double? Result { get; set; }

    public void OnPost()
    {
        double cube = Math.Pow(Side, 3);
        double hemisphere = (2.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);

        Result = cube - hemisphere;
    }
}