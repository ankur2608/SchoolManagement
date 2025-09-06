using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;

public class BuilderController : Controller
{
    private static readonly HttpClient httpClient = new HttpClient();
    private const string ApiKey = "YOUR_BUILDER_API_KEY";

    public async Task<ActionResult> Render(string path = "/")
    {
        if (string.IsNullOrEmpty(path)) path = "/";
        else path = "/" + path;

        string url = $"https://cdn.builder.io/api/v3/content/page?apiKey={ApiKey}&url={path}";
        var response = await httpClient.GetStringAsync(url);
        var data = JObject.Parse(response);

        ViewBag.Page = data["results"].First;
        return View("BuilderPage");
    }
}
