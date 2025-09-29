using System.Diagnostics;
using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using ABCRetailWebApp.Models;
using ABCRetailWebApp.Services;

namespace ABCRetailWebApp.Controllers;


public class HomeController : Controller
{
    private readonly AzureStorageService _storageService;
    private readonly ILogger<HomeController> _logger;
    private readonly AzureStorageService _azureStorageService;

    
    public HomeController(AzureStorageService storageService, ILogger<HomeController> logger)
    {
        _storageService = storageService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file != null)
        {
            await _storageService.UploadToBlobAsync("productimages", file.FileName, file.OpenReadStream());
            await _storageService.SendQueueMessageAsync("orderqueue", $"Uploaded: {file.FileName}");
            return Content("Image uploaded and queue message sent.");
        }

        return BadRequest("No file selected.");
    }

    [HttpGet]
    public async Task<IActionResult> InitializeTables()
    {
        string partitionKey = "Electronics";
        string rowKey = Guid.NewGuid().ToString();
        string name = "Sample Product";
        string description = "Sample product stored in Azure Table Storage";

        await _azureStorageService.StoreInTableAsync(partitionKey, rowKey, name, description);
        return Content("Tables initialized and populated.");
    }

    [HttpGet]
    public async Task<IActionResult> SendQueueMessage()
    {
        await _azureStorageService.SendQueueMessageAsync("Order transaction message");
        return Content("Message sent to Azure Queue");
    }

    [HttpGet]
    public async Task<IActionResult> LogToAzureFiles()
    {
        string logContent = $"Log entry at {DateTime.UtcNow}";
        await _azureStorageService.WriteToFileShareAsync(logContent);
        return Content("Log written to Azure File Share");
    }

    public async Task<IActionResult> AddSampleProduct()
    {
        await _storageService.StoreProductEntityAsync("Electronics", "P999", "Demo Product", "Temporary product for testing");
        return Content("Sample product stored in Azure Table.");
    }

    public async Task<IActionResult> ReadQueueMessages()
    {
        var messages = await _storageService.ReceiveQueueMessagesAsync("orderqueue");
        return Content("Messages:\n" + string.Join("\n", messages));
    }

    public async Task<IActionResult> UploadLog()
    {
        await _storageService.UploadLogFileAsync("logfileshare", "logs", "log.txt", "System event: upload test at " + DateTime.Now);
        return Content("Log uploaded to Azure Files.");
    }

    public async Task<IActionResult> DownloadLog()
    {
        var log = await _storageService.DownloadLogFileAsync("logfileshare", "logs", "log.txt");
        return Content("Log content:\n" + log);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
