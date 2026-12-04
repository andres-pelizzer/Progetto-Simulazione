namespace Client.Services;

using System.Net.Http.Json;
using Client.Models;

public class RichiesteService
{
  private readonly HttpClient _http;
  public RichiesteService(HttpClient http) => _http = http;

  public async Task<List<RichiestaModel>> GetRichieste() =>
      await _http.GetFromJsonAsync<List<RichiestaModel>>("api/richieste") ?? new();

  public async Task<List<CategoriaModel>> GetCategorie() =>
      await _http.GetFromJsonAsync<List<CategoriaModel>>("api/categorie") ?? new();

  // Converte DateTime? (DatePicker) in DateOnly (API)
  private static object ToBody(RichiestaInputModel m) => new
  {
    dataInizio = DateOnly.FromDateTime(m.DataInizio!.Value),
    dataFine = DateOnly.FromDateTime(m.DataFine!.Value),
    categoriaId = m.CategoriaId,
    motivazione = m.Motivazione
  };

  public async Task<string?> Crea(RichiestaInputModel m) =>
      await Esito(await _http.PostAsJsonAsync("api/richieste", ToBody(m)));

  public async Task<string?> Modifica(int id, RichiestaInputModel m) =>
      await Esito(await _http.PutAsJsonAsync($"api/richieste/{id}", ToBody(m)));

  public async Task<string?> Elimina(int id) =>
      await Esito(await _http.DeleteAsync($"api/richieste/{id}"));


  public async Task<List<RichiestaModel>> GetDaApprovare() =>
      await _http.GetFromJsonAsync<List<RichiestaModel>>("api/richieste/da-approvare") ?? new();

  public async Task<string?> Approva(int id) =>
      await Esito(await _http.PutAsync($"api/richieste/{id}/approva", null));

  public async Task<string?> Rifiuta(int id) =>
      await Esito(await _http.PutAsync($"api/richieste/{id}/rifiuta", null));


  public async Task<List<StatisticaModel>> GetStatistiche(int? utenteId, DateTime? mese)
  {
    var parametri = new List<string>();
    if (utenteId != null) parametri.Add($"utenteId={utenteId}");
    if (mese != null) parametri.Add($"mese={mese.Value:yyyy-MM}");   // il formato che l'API si aspetta

    var url = "api/statistiche" + (parametri.Count > 0 ? "?" + string.Join("&", parametri) : "");
    return await _http.GetFromJsonAsync<List<StatisticaModel>>(url) ?? new();
  }


  // null = ok; altrimenti il testo che l'API ha messo nel 400
  private static async Task<string?> Esito(HttpResponseMessage resp)
  {
    if (resp.IsSuccessStatusCode) return null;
    if (resp.StatusCode == System.Net.HttpStatusCode.BadRequest)
      return await resp.Content.ReadAsStringAsync();
    return "Operazione non riuscita";
  }





}