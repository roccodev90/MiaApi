using System.Net;
using System.Net.Http.Json;
using MiaApi.DTOs;

namespace MiaApi.Tests;

public class ProdottiEndpointTests : IClassFixture<MiaApiFactory>
{
    private readonly HttpClient _client;

    public ProdottiEndpointTests(MiaApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Restituisce200()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync("/api/prodotti?page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_SenzaDatiValidi_Restituisce400()
    {
        await AuthenticateAsync();
        var response = await _client.PostAsJsonAsync("/api/prodotti", new CreaProdottoDto
        {
            Nome = "",
            Quantita = 0,
            CategoriaId = 0
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ConCategoriaValida_Restituisce201()
    {
        await AuthenticateAsync();

        // Arrange — prima crea una categoria
        var categoriaResponse = await _client.PostAsJsonAsync("/api/categorie", new CreaCategoriaDto
        {
            Nome = "Latticini"
        });
        categoriaResponse.EnsureSuccessStatusCode();

        var categoria = await categoriaResponse.Content.ReadFromJsonAsync<CategoriaDto>();
        Assert.NotNull(categoria);

        // Act — crea un prodotto collegato alla categoria
        var response = await _client.PostAsJsonAsync("/api/prodotti", new CreaProdottoDto
        {
            Nome = "Latte",
            Quantita = 2,
            CategoriaId = categoria!.Id
        });

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var prodotto = await response.Content.ReadFromJsonAsync<ProdottoDto>();
        Assert.NotNull(prodotto);
        Assert.Equal("Latte", prodotto!.Nome);
        Assert.Equal(2, prodotto.Quantita);
        Assert.Equal(categoria.Id, prodotto.CategoriaId);
        Assert.Equal("Latticini", prodotto.CategoriaNome);
    }

    [Fact]
    public async Task Delete_ProdottoEsistente_Restituisce204()
    {
        await AuthenticateAsync();

        // Arrange - crea categoria
        var categoriaResponse = await _client.PostAsJsonAsync("/api/categorie", new CreaCategoriaDto
        {
            Nome = "Latticini"
        });
        categoriaResponse.EnsureSuccessStatusCode();

        var categoria = await categoriaResponse.Content.ReadFromJsonAsync<CategoriaDto>();
        Assert.NotNull(categoria);

        // Arrange - crea prodotto
        var createResponse = await _client.PostAsJsonAsync("/api/prodotti", new CreaProdottoDto
        {
            Nome = "Latte",
            Quantita = 2,
            CategoriaId = categoria!.Id
        });
        createResponse.EnsureSuccessStatusCode();

        var prodotto = await createResponse.Content.ReadFromJsonAsync<ProdottoDto>();
        Assert.NotNull(prodotto);

        // Act - elimina prodotto
        var deleteResponse = await _client.DeleteAsync($"/api/prodotti/{prodotto!.Id}");

        // Assert - delete ok
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Assert - prodotto non più esistente
        var getResponse = await _client.GetAsync($"/api/prodotti/{prodotto.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task AuthenticateAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Username = "admin",
            Password = "admin123"
        });

        response.EnsureSuccessStatusCode();

        var login = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(login);

        _client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", login!.Token);
    }
}
