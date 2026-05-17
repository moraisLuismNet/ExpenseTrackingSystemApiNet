using System.Globalization;
using System.Text;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Services;

public class ExportService : IExportService
{
    private readonly IExpenseRepository _expenseRepository;

    public ExportService(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<byte[]> ExportToCsvAsync(string userEmail, int? month = null, int? year = null, int? categoryId = null)
    {
        var expenses = await GetFilteredExpenses(userEmail, month, year, categoryId);

        var sb = new StringBuilder();
        sb.AppendLine("Id,Description,Amount,Date,Category");

        foreach (var expense in expenses)
        {
            sb.AppendLine($"{expense.Id},{EscapeCsv(expense.Description)},{expense.Amount:F2},{expense.Date:yyyy-MM-dd},{EscapeCsv(expense.Category?.Name ?? "")}");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<byte[]> ExportToPdfAsync(string userEmail, int? month = null, int? year = null, int? categoryId = null)
    {
        var expenses = await GetFilteredExpenses(userEmail, month, year, categoryId);
        var total = expenses.Sum(e => e.Amount);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Text("Expense Report").SemiBold().FontSize(18).AlignCenter();

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Green.Medium).Padding(5).Text("Description").FontColor(Colors.White).SemiBold();
                        header.Cell().Background(Colors.Green.Medium).Padding(5).Text("Amount").FontColor(Colors.White).SemiBold().AlignRight();
                        header.Cell().Background(Colors.Green.Medium).Padding(5).Text("Date").FontColor(Colors.White).SemiBold().AlignCenter();
                        header.Cell().Background(Colors.Green.Medium).Padding(5).Text("Category").FontColor(Colors.White).SemiBold();
                    });

                    foreach (var expense in expenses)
                    {
                        table.Cell().Padding(3).Text(expense.Description);
                        table.Cell().Padding(3).Text(expense.Amount.ToString("F2", CultureInfo.InvariantCulture)).AlignRight();
                        table.Cell().Padding(3).Text(expense.Date.ToString("yyyy-MM-dd")).AlignCenter();
                        table.Cell().Padding(3).Text(expense.Category?.Name ?? "");
                    }
                });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span($"Total: ${total:F2}").SemiBold().FontSize(12);
                        text.EmptyLine();
                        text.Span($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
            });
        });

        return document.GeneratePdf();
    }

    private async Task<IEnumerable<Domain.Entities.Expense>> GetFilteredExpenses(string userEmail, int? month, int? year, int? categoryId)
    {
        if (month.HasValue && year.HasValue && categoryId.HasValue)
        {
            var byMonth = await _expenseRepository.GetByMonthAsync(userEmail, month.Value, year.Value);
            return byMonth.Where(e => e.CategoryId == categoryId.Value).ToList();
        }

        if (month.HasValue && year.HasValue)
            return await _expenseRepository.GetByMonthAsync(userEmail, month.Value, year.Value);

        if (categoryId.HasValue)
            return await _expenseRepository.GetByCategoryAsync(userEmail, categoryId.Value);

        return await _expenseRepository.GetAllAsync(userEmail);
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
