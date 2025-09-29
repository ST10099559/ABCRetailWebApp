using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ABCRetailWebApp.Services
{
    public class AzureStorageService
    {
        private readonly string _connectionString;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly QueueServiceClient _queueServiceClient;
        private readonly ShareServiceClient _fileServiceClient;
        private readonly TableServiceClient _tableServiceClient;

        public AzureStorageService(IConfiguration configuration)
        {
            _connectionString = configuration["Azure:StorageAccountConnectionString"];
            _blobServiceClient = new BlobServiceClient(_connectionString);
            _queueServiceClient = new QueueServiceClient(_connectionString);
            _fileServiceClient = new ShareServiceClient(_connectionString);
            _tableServiceClient = new TableServiceClient(_connectionString);
        }

        public async Task InitializeTablesAsync()
        {
            var tableServiceClient = new TableServiceClient(_connectionString);

            var productTable = tableServiceClient.GetTableClient("Products");
            await productTable.CreateIfNotExistsAsync();

            var productCategories = new Dictionary<string, List<(string RowKey, string Name, string Desc)>>()
            {
                ["Electronics"] = new List<(string, string, string)>
        {
            ("P001", "Samsung Galaxy S24", "128GB smartphone"),
            ("P002", "Sony 55\" 4K TV", "Ultra HD Smart TV"),
            ("P003", "Apple AirPods Pro", "Wireless earbuds"),
            ("P004", "Dell XPS 13", "Compact ultrabook"),
            ("P005", "Nintendo Switch", "Gaming console"),
            ("P006", "Logitech MX Master 3", "Ergonomic mouse"),
            ("P007", "Kindle Paperwhite", "E-reader"),
            ("P008", "HP OfficeJet Printer", "Wireless color printer"),
            ("P009", "GoPro HERO11", "Action camera"),
            ("P010", "Anker Portable Charger", "20,000mAh power bank")
        },
                ["Clothing"] = new List<(string, string, string)>
        {
            ("P011", "Men's T-Shirt", "100% cotton crew neck"),
            ("P012", "Women's Jeans", "High-rise stretch denim"),
            ("P013", "Kids Hoodie", "Warm fleece for kids"),
            ("P014", "Summer Dress", "Floral lightweight dress"),
            ("P015", "Sports Jacket", "Water-resistant outerwear"),
            ("P016", "Running Shoes", "Breathable performance sneakers"),
            ("P017", "Wool Scarf", "Winter accessory"),
            ("P018", "Leather Belt", "Classic men's belt"),
            ("P019", "Yoga Pants", "High-waist activewear"),
            ("P020", "Beanie Hat", "Knitted beanie for cold weather")
        },
                ["HomeAppliances"] = new List<(string, string, string)>
        {
            ("P021", "Microwave Oven", "1000W digital microwave"),
            ("P022", "Refrigerator", "Double door with freezer"),
            ("P023", "Toaster", "2-slice toaster with crumb tray"),
            ("P024", "Coffee Maker", "Programmable coffee brewer"),
            ("P025", "Blender", "Smoothie blender 700W"),
            ("P026", "Air Purifier", "HEPA filtration system"),
            ("P027", "Electric Kettle", "1.7L stainless steel"),
            ("P028", "Vacuum Cleaner", "Bagless upright vacuum"),
            ("P029", "Dishwasher", "Energy efficient model"),
            ("P030", "Washer Dryer Combo", "Front-load 2-in-1 unit")
        },
                ["Furniture"] = new List<(string, string, string)>
        {
            ("P031", "Sofa Set", "3-seater with cushions"),
            ("P032", "Dining Table", "6-person wooden table"),
            ("P033", "Office Chair", "Ergonomic mesh back"),
            ("P034", "Bookshelf", "5-tier wooden shelf"),
            ("P035", "Bed Frame", "Queen size with storage"),
            ("P036", "Coffee Table", "Tempered glass top"),
            ("P037", "TV Stand", "Modern media console"),
            ("P038", "Wardrobe", "2-door storage cabinet"),
            ("P039", "Bar Stools", "Set of 2 with backrest"),
            ("P040", "Nightstand", "2-drawer bedside table")
        },
                ["SportsAndOutdoors"] = new List<(string, string, string)>
        {
            ("P041", "Mountain Bike", "21-speed aluminum frame"),
            ("P042", "Camping Tent", "4-person waterproof tent"),
            ("P043", "Yoga Mat", "Non-slip exercise mat"),
            ("P044", "Hiking Backpack", "40L outdoor pack"),
            ("P045", "Tennis Racket", "Lightweight graphite frame"),
            ("P046", "Football", "Standard size training ball"),
            ("P047", "Dumbbell Set", "Adjustable weight set"),
            ("P048", "Jump Rope", "Speed training rope"),
            ("P049", "Inflatable Kayak", "2-person lake kayak"),
            ("P050", "Golf Club Set", "Complete right-hand set")
        },
                ["ToysAndGames"] = new List<(string, string, string)>
        {
            ("P051", "Lego City Set", "Construction blocks kit"),
            ("P052", "Barbie Doll", "Career series doll"),
            ("P053", "RC Car", "Rechargeable remote control car"),
            ("P054", "Puzzle 1000pc", "Landscape puzzle"),
            ("P055", "Board Game", "Strategy family board game"),
            ("P056", "Stuffed Bear", "Large plush toy"),
            ("P057", "Crayons Set", "64-color set for kids"),
            ("P058", "Play Kitchen", "Interactive toy kitchen"),
            ("P059", "Drone Mini", "Toy quadcopter"),
            ("P060", "Water Gun", "Pump-action blaster")
        },
                ["Books"] = new List<(string, string, string)>
        {
            ("P061", "The Great Gatsby", "Classic novel by F. Scott Fitzgerald"),
            ("P062", "1984", "Dystopian novel by George Orwell"),
            ("P063", "To Kill a Mockingbird", "Harper Lee classic"),
            ("P064", "Harry Potter 1", "The Sorcerer's Stone"),
            ("P065", "Sapiens", "A Brief History of Humankind"),
            ("P066", "Atomic Habits", "Self-help by James Clear"),
            ("P067", "The Hobbit", "Fantasy adventure by Tolkien"),
            ("P068", "Educated", "Memoir by Tara Westover"),
            ("P069", "Becoming", "Michelle Obama autobiography"),
            ("P070", "Rich Dad Poor Dad", "Finance bestseller")
        },
                ["HealthAndBeauty"] = new List<(string, string, string)>
        {
            ("P071", "Vitamin C Serum", "Skin brightening formula"),
            ("P072", "Multivitamins", "Daily tablets for adults"),
            ("P073", "Face Mask Pack", "Hydrating sheet masks"),
            ("P074", "Hair Dryer", "Ionic technology hair dryer"),
            ("P075", "Electric Toothbrush", "Rechargeable brush with timer"),
            ("P076", "Shampoo + Conditioner", "Hair repair duo"),
            ("P077", "Body Lotion", "Moisturizing shea butter"),
            ("P078", "Sunscreen SPF50", "Water resistant UV protection"),
            ("P079", "Massage Gun", "Deep tissue muscle relief"),
            ("P080", "Makeup Brush Set", "12-piece professional kit")
        },
                ["Automotive"] = new List<(string, string, string)>
        {
            ("P081", "Car Vacuum", "Portable 12V cleaner"),
            ("P082", "Dash Cam", "1080p front camera"),
            ("P083", "GPS Navigator", "Voice-guided directions"),
            ("P084", "Steering Wheel Cover", "Leather anti-slip"),
            ("P085", "Car Seat Organizer", "Back seat storage pockets"),
            ("P086", "Tire Inflator", "Electric air compressor"),
            ("P087", "Car Cover", "Weatherproof universal size"),
            ("P088", "Phone Mount", "Windshield suction type"),
            ("P089", "LED Headlights", "High brightness bulbs"),
            ("P090", "Motor Oil 5W-30", "Full synthetic")
        },
                ["PetSupplies"] = new List<(string, string, string)>
        {
            ("P091", "Dry Dog Food", "Large breed formula"),
            ("P092", "Cat Scratching Post", "Tall sisal tower"),
            ("P093", "Dog Leash", "6ft heavy-duty leash"),
            ("P094", "Pet Bed", "Orthopedic memory foam"),
            ("P095", "Fish Tank", "10-gallon aquarium"),
            ("P096", "Bird Cage", "Medium size for parakeets"),
            ("P097", "Cat Litter Box", "Covered with filter"),
            ("P098", "Pet Shampoo", "Oatmeal-based cleanser"),
            ("P099", "Chew Toys", "Durable rubber bones"),
            ("P100", "Hamster Wheel", "Quiet spinning design")
        },
            };

            foreach (var category in productCategories)
            {
                foreach (var record in category.Value)
                {
                    var entity = new TableEntity(category.Key, record.RowKey)
            {
                { "Name", record.Name },
                { "Description", record.Desc }
            };
                    await productTable.UpsertEntityAsync(entity);
                }
            }

            var customerTable = tableServiceClient.GetTableClient("Customers");
            await customerTable.CreateIfNotExistsAsync();

            var customerSegments = new Dictionary<string, List<(string RowKey, string Name, string Desc)>>();

            for (int i = 1; i <= 10; i++)
            {
                string segmentKey = i switch
                {
                    1 => "NewCustomers",
                    2 => "ReturningCustomers",
                    3 => "VIPCustomers",
                    4 => "PromoSubscribers",
                    5 => "HolidayShoppers",
                    6 => "MobileAppUsers",
                    7 => "InternationalCustomers",
                    8 => "StudentCustomers",
                    9 => "SeniorCustomers",
                    10 => "InactiveCustomers",
                    _ => $"Segment{i}"
                };

                var profiles = new List<(string, string, string)>();
                for (int j = 1; j <= 10; j++)
                {
                    string id = $"C{i:D2}{j:D2}";
                    string name = $"{segmentKey}User{j}";
                    string desc = $"Profile for {segmentKey.Replace("Customers", "").Replace("PromoSubscribers", "promo subscriber")} #{j}";
                    profiles.Add((id, name, desc));
                }
                customerSegments[segmentKey] = profiles;
            }

            foreach (var segment in customerSegments)
            {
                foreach (var record in segment.Value)
                {
                    var entity = new TableEntity(segment.Key, record.RowKey)
            {
                { "Name", record.Name },
                { "Description", record.Desc }
            };
                    await customerTable.UpsertEntityAsync(entity);
                }
            }
        }

        public async Task StoreInTableAsync(string partitionKey, string rowKey, string name, string description)
        {
            var serviceClient = new TableServiceClient(_connectionString);
            var tableClient = serviceClient.GetTableClient("Products");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity(partitionKey, rowKey)
            {
                {"Name", name},
                {"Description", description}
            };

            await tableClient.AddEntityAsync(entity);
        }

        public async Task StoreProductEntityAsync(string category, string productId, string name, string description)
        {
            var tableClient = _tableServiceClient.GetTableClient("Products");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity(category, productId)
            {
                { "Name", name },
                { "Description", description }
            };

            await tableClient.UpsertEntityAsync(entity);
        }

        public async Task StoreCustomerEntityAsync(string segment, string customerId, string name, string description)
        {
            var tableClient = _tableServiceClient.GetTableClient("Customers");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity(segment, customerId)
            {
                { "Name", name },
                { "Description", description }
            };

            await tableClient.UpsertEntityAsync(entity);
        }

        public async Task UploadBlobAsync(Stream fileStream, string fileName)
        {
            var blobClient = new BlobServiceClient(_connectionString);
            var containerClient = blobClient.GetBlobContainerClient("productimages");
            await containerClient.CreateIfNotExistsAsync();

            var blob = containerClient.GetBlobClient(fileName);
            await blob.UploadAsync(fileStream, overwrite: true);
        }

        public async Task UploadToBlobAsync(string containerName, string fileName, Stream content)
        {
            var container = _blobServiceClient.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync();
            var blobClient = container.GetBlobClient(fileName);
            await blobClient.UploadAsync(content, overwrite: true);
        }

        public async Task<Stream> DownloadBlobAsync(string containerName, string fileName)
        {
            var container = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = container.GetBlobClient(fileName);
            var response = await blobClient.DownloadAsync();
            return response.Value.Content;
        }

        public async Task SendQueueMessageAsync(string message)
        {
            var queueClient = new QueueServiceClient(_connectionString);
            var queue = queueClient.GetQueueClient("orderqueue");
            await queue.CreateIfNotExistsAsync();

            await queue.SendMessageAsync(message);
        }

        public async Task SendQueueMessageAsync(string queueName, string message)
        {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            await queueClient.CreateIfNotExistsAsync();
            await queueClient.SendMessageAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes(message)));
        }

        public async Task<List<string>> ReceiveQueueMessagesAsync(string queueName, int maxMessages = 5)
        {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var messages = new List<string>();

            if (await queueClient.ExistsAsync())
            {
                QueueMessage[] retrievedMessages = await queueClient.ReceiveMessagesAsync(maxMessages);

                foreach (QueueMessage msg in retrievedMessages)
                {
                    var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(msg.MessageText));
                    messages.Add(decoded);

                    // Optionally delete message after reading
                    await queueClient.DeleteMessageAsync(msg.MessageId, msg.PopReceipt);
                }
            }

            return messages;
        }

        public async Task WriteToFileShareAsync(string fileContent)
        {
            var shareClient = new ShareServiceClient(_connectionString);
            var share = shareClient.GetShareClient("logfileshare");
            await share.CreateIfNotExistsAsync();

            var directory = share.GetDirectoryClient("logs");
            await directory.CreateIfNotExistsAsync();

            var fileClient = directory.GetFileClient("log.txt");

            byte[] byteArray = Encoding.UTF8.GetBytes(fileContent);
            using (var stream = new MemoryStream(byteArray))
            {
                await fileClient.CreateAsync(stream.Length);
                await fileClient.UploadAsync(stream);
            }
        }

        public async Task UploadLogFileAsync(string shareName, string directoryName, string fileName, string content)
        {
            var shareClient = _fileServiceClient.GetShareClient(shareName);
            await shareClient.CreateIfNotExistsAsync();

            var directoryClient = shareClient.GetDirectoryClient(directoryName);
            await directoryClient.CreateIfNotExistsAsync();

            var fileClient = directoryClient.GetFileClient(fileName);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
            await fileClient.CreateAsync(stream.Length);
            await fileClient.UploadAsync(stream);
        }

        public async Task<string> DownloadLogFileAsync(string shareName, string directoryName, string fileName)
        {
            var fileClient = _fileServiceClient
                .GetShareClient(shareName)
                .GetDirectoryClient(directoryName)
                .GetFileClient(fileName);

            var download = await fileClient.DownloadAsync();
            using var reader = new StreamReader(download.Value.Content);
            return await reader.ReadToEndAsync();
        }

    }
}
