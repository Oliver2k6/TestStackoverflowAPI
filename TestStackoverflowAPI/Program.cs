using HtmlAgilityPack;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;

// Classe pour désérialiser le JSON retourné par l'API
public class Apistackexchange
{
    [JsonPropertyName("has_more")]
    public bool Has_more { get; set; }

    [JsonPropertyName("items")]
    public List<ApistackexchangeItemItemItem> Items { get; set; } = new();

    [JsonPropertyName("quota_max")]
    public int Quota_max { get; set; }

    [JsonPropertyName("quota_remaining")]
    public int Quota_remaining { get; set; }
}
public class ApistackexchangeItemItemItem
{
    [JsonPropertyName("answer_count")]
    public int Answer_count { get; set; }

    [JsonPropertyName("content_license")]
    public string? Content_license { get; set; }

    [JsonPropertyName("creation_date")]
    public int Creation_date { get; set; }

    [JsonPropertyName("is_answered")]
    public bool Is_answered { get; set; }

    [JsonPropertyName("last_activity_date")]
    public int Last_activity_date { get; set; }

    [JsonPropertyName("link")]
    public string Link { get; set; } = string.Empty;

    [JsonPropertyName("owner")]
    public ApistackexchangeItemItemItemOwnerItem Owner { get; set; } = new();

    [JsonPropertyName("question_id")]
    public int Question_id { get; set; }

    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("view_count")]
    public int View_count { get; set; }

    [JsonPropertyName("last_edit_date")]
    public int? Last_edit_date { get; set; }

    [JsonPropertyName("closed_date")]
    public int? Closed_date { get; set; }

    [JsonPropertyName("closed_reason")]
    public string? Closed_reason { get; set; }

    [JsonPropertyName("accepted_answer_id")]
    public int? Accepted_answer_id { get; set; }

}
public class ApistackexchangeItemItemItemOwnerItem
{
    [JsonPropertyName("account_id")]
    public int Account_id { get; set; }

    [JsonPropertyName("display_name")]
    public string Display_name { get; set; } = string.Empty;

    [JsonPropertyName("link")]
    public string Link { get; set; } = string.Empty;

    [JsonPropertyName("profile_image")]
    public string Profile_image { get; set; } = string.Empty;

    [JsonPropertyName("reputation")]
    public int Reputation { get; set; }

    [JsonPropertyName("user_id")]
    public int User_id { get; set; }

    [JsonPropertyName("user_type")]
    public string User_type { get; set; } = string.Empty;

    [JsonPropertyName("accept_rate")]
    public int? Accept_rate { get; set; }

}


internal class Program
{
    private static async Task Main(string[] args)
    {

        string urlPage = "https://stackoverflow.com/questions?tab=Newest";
        string urlAPI = "https://api.stackexchange.com/2.3/questions?order=desc&sort=creation&site=stackoverflow";

        // Pour stocker la valeur du premier titre de la page
        string titrePremiereQuestionPage = "";
        // Pour stocker la valeur du premier titre de l'API
        String titrePremiereQuestionAPI = "";

 

        /*
         *  1/ Récupération du titre de la première question par l'API
         */
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("    1/ Récupération du titre de la première question par l'API ");
        Console.WriteLine("----------------------------------------------------------------------");

        // Instancie une nouvelle requette http
        HttpClient client = new HttpClient();
        try
        {
            client.DefaultRequestHeaders.Add("User-Agent", "MyApp/1.0");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            // Récupère la réponse HTTP
            HttpResponseMessage response = await client.GetAsync(urlAPI);
            // Déclenche une exception si le status code est OK
            response.EnsureSuccessStatusCode();
            // Récupère le body de la réponse dans ujne chaine
            string responseBody = await response.Content.ReadAsStringAsync();
            // Désérialise dans le classe 
            var obj = JsonSerializer.Deserialize<Apistackexchange>(responseBody);
            titrePremiereQuestionAPI = obj.Items[0].Title.ToString();
            Console.WriteLine("Titre de la première question remonté par l'API = ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(titrePremiereQuestionAPI + "\n");
            Console.ResetColor();
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Une exception a été levée ! Message: {e.Message}");
        }

        /*
         2/ Récupération du titre de la première question dans la page web
 */

        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("    2 / Récupération du titre de la première question dans la page ");
        Console.WriteLine("----------------------------------------------------------------------");

        try
        {
            // Instancie une nouvelle page
            HtmlWeb webPage = new HtmlWeb();
            // Charge la page
            HtmlDocument documentPage = webPage.Load(urlPage);
            // Sélection de la première question à l'aide du XPath
            HtmlNode ElementTitrePremiereQuestionPage = documentPage.DocumentNode.SelectSingleNode("/ html / body / div[5] / div[3] / div[1] / div[3] / div / div[1] / div / div[2] / h3 / a / span");
            // Récupération du contenu (titre)
            titrePremiereQuestionPage = ElementTitrePremiereQuestionPage.InnerHtml;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Une exception a été levée ! Message: {e.Message}");
        }

        Console.WriteLine("Titre de la première question dans la page = ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(titrePremiereQuestionPage + "\n");
        Console.ResetColor();


        /*
         *      Teste l'égalité entre la page et l'API
         */
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("    3/ Test de l'égalité entre l'API et la page");
        Console.WriteLine("----------------------------------------------------------------------");

        if (titrePremiereQuestionPage == titrePremiereQuestionAPI)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Page et API = OK \n");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Page et API = KO \n");
        }
        Console.ResetColor();
        Console.WriteLine("Appuyer sur une touche pour continuer ... \n");
        Console.ReadLine();
    }
}