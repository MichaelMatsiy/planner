using Planner.Shared.DTOs;
using System.Net.Http.Json;
using System.Text.Json;

namespace Planner.Client.Services;

public class ApiService(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    // Months
    public async Task<List<MonthDto>?> GetMonthsAsync()
    {
        try { return await http.GetFromJsonAsync<List<MonthDto>>("/api/months", JsonOpts); }
        catch { return null; }
    }

    public async Task<MonthDetailDto?> GetMonthAsync(int id)
    {
        try { return await http.GetFromJsonAsync<MonthDetailDto>($"/api/months/{id}", JsonOpts); }
        catch { return null; }
    }

    public async Task<MonthDto?> CreateMonthAsync(CreateMonthRequest req)
    {
        var res = await http.PostAsJsonAsync("/api/months", req);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<MonthDto>(JsonOpts);
    }

    public Task DeleteMonthAsync(int id) => http.DeleteAsync($"/api/months/{id}");

    // Planned Payments
    public async Task<PlannedPaymentDto?> CreatePaymentAsync(int monthId, CreatePlannedPaymentRequest req)
    {
        var res = await http.PostAsJsonAsync($"/api/months/{monthId}/payments", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<PlannedPaymentDto>(JsonOpts) : null;
    }

    public async Task<PlannedPaymentDto?> UpdatePaymentAsync(int monthId, int id, UpdatePlannedPaymentRequest req)
    {
        var res = await http.PatchAsJsonAsync($"/api/months/{monthId}/payments/{id}", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<PlannedPaymentDto>(JsonOpts) : null;
    }

    public Task DeletePaymentAsync(int monthId, int id) =>
        http.DeleteAsync($"/api/months/{monthId}/payments/{id}");

    // Templates
    public Task<List<PaymentTemplateDto>?> GetTemplatesAsync() =>
        http.GetFromJsonAsync<List<PaymentTemplateDto>>("/api/templates", JsonOpts);

    public async Task<PaymentTemplateDto?> CreateTemplateAsync(CreatePaymentTemplateRequest req)
    {
        var res = await http.PostAsJsonAsync("/api/templates", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<PaymentTemplateDto>(JsonOpts) : null;
    }

    public Task DeleteTemplateAsync(int id) => http.DeleteAsync($"/api/templates/{id}");

    // Important Dates
    public async Task<ImportantDateDto?> CreateDateAsync(int monthId, CreateImportantDateRequest req)
    {
        var res = await http.PostAsJsonAsync($"/api/months/{monthId}/dates", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<ImportantDateDto>(JsonOpts) : null;
    }

    public async Task<ImportantDateDto?> UpdateDateAsync(int monthId, int id, UpdateImportantDateRequest req)
    {
        var res = await http.PatchAsJsonAsync($"/api/months/{monthId}/dates/{id}", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<ImportantDateDto>(JsonOpts) : null;
    }

    public Task DeleteDateAsync(int monthId, int id) =>
        http.DeleteAsync($"/api/months/{monthId}/dates/{id}");

    // Tasks
    public async Task<MonthTaskDto?> CreateTaskAsync(int monthId, CreateMonthTaskRequest req)
    {
        var res = await http.PostAsJsonAsync($"/api/months/{monthId}/tasks", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<MonthTaskDto>(JsonOpts) : null;
    }

    public async Task<MonthTaskDto?> UpdateTaskAsync(int monthId, int id, UpdateMonthTaskRequest req)
    {
        var res = await http.PatchAsJsonAsync($"/api/months/{monthId}/tasks/{id}", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<MonthTaskDto>(JsonOpts) : null;
    }

    public Task DeleteTaskAsync(int monthId, int id) =>
        http.DeleteAsync($"/api/months/{monthId}/tasks/{id}");

    // Transactions
    public async Task<TransactionDto?> CreateTransactionAsync(int monthId, CreateTransactionRequest req)
    {
        var res = await http.PostAsJsonAsync($"/api/months/{monthId}/transactions", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TransactionDto>(JsonOpts) : null;
    }

    public async Task<TransactionDto?> UpdateTransactionAsync(int monthId, int id, UpdateTransactionRequest req)
    {
        var res = await http.PatchAsJsonAsync($"/api/months/{monthId}/transactions/{id}", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TransactionDto>(JsonOpts) : null;
    }

    public Task DeleteTransactionAsync(int monthId, int id) =>
        http.DeleteAsync($"/api/months/{monthId}/transactions/{id}");

    // Categories
    public Task<List<CategoryDto>?> GetCategoriesAsync() =>
        http.GetFromJsonAsync<List<CategoryDto>>("/api/categories", JsonOpts);

    public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryRequest req)
    {
        var res = await http.PostAsJsonAsync("/api/categories", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<CategoryDto>(JsonOpts) : null;
    }

    public Task DeleteCategoryAsync(int id) => http.DeleteAsync($"/api/categories/{id}");

    // Exchange Rates
    public Task<ExchangeRateDto?> GetExchangeRatesAsync() =>
        http.GetFromJsonAsync<ExchangeRateDto>("/api/exchange-rates", JsonOpts);

    // Stats
    public async Task<List<WeeklySpendPoint>?> GetWeeklySpendAsync()
    {
        try { return await http.GetFromJsonAsync<List<WeeklySpendPoint>>("/api/stats/weekly-spend", JsonOpts); }
        catch { return null; }
    }
}
