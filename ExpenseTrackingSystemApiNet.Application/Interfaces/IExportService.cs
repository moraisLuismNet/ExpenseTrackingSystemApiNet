namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportToCsvAsync(string userEmail, int? month = null, int? year = null, int? categoryId = null);
    Task<byte[]> ExportToPdfAsync(string userEmail, int? month = null, int? year = null, int? categoryId = null);
}
