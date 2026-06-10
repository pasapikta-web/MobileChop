using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Flash_Access.Models;

namespace Flash_Access.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private static List<Product> _products = new List<Product>();

        static HomeController()
        {
            string[] categories = { "Чехлы", "Стекла", "Зарядные устройства", "Повербанки", "Кабели" };

            string[] caseImgs = {
                "https://images.unsplash.com/photo-1605787020600-b9ebd5df1d07?w=600&q=80",
                "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?w=600&q=80",
                "https://images.unsplash.com/photo-1592890288564-76628a30a657?w=600&q=80"
            };
            string[] glassImgs = {
                "https://images.unsplash.com/photo-1583394838336-acd977736f90?w=600&q=80",
                "https://images.unsplash.com/photo-1611532736597-de2d4265fba3?w=600&q=80"
            };
            string[] chargerImgs = {
                "https://images.unsplash.com/photo-1622445262465-2481c4574875?w=600&q=80",
                "https://images.unsplash.com/photo-1616348436168-de43ad0db179?w=600&q=80"
            };
            string[] powerbankImgs = {
                "https://images.unsplash.com/photo-1609592424109-dd9892f1b177?w=600&q=80",
                "https://images.unsplash.com/photo-1585338107529-13afc5f02586?w=600&q=80"
            };
            string[] cableImgs = {
                "https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=600&q=80"
            };

            for (int i = 1; i <= 100; i++)
            {
                string category = categories[(i - 1) % categories.Length];
                string name = "";
                string img = "";
                List<string> options = new List<string>();
                List<string> features = new List<string>();
                decimal basePrice = 1000 + (i * 45);

                switch (category)
                {
                    case "Чехлы":
                        name = $"Flash Case Series {i}";
                        img = caseImgs[(i - 1) % caseImgs.Length];
                        options = new List<string> { "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14 Pro" };
                        features = new List<string> { "Защита от царапин", "Поддержка MagSafe", "Защита камер 1.2мм" };
                        break;
                    case "Стекла":
                        name = $"Flash Ultra Glass {i}";
                        img = glassImgs[(i - 1) % glassImgs.Length];
                        options = new List<string> { "iPhone 15 / 15 Pro", "iPhone 15 Pro Max", "iPhone 14 / 14 Pro" };
                        features = new List<string> { "Олеофобное покрытие", "Твердость 9H", "Полный клей" };
                        break;
                    case "Зарядные устройства":
                        name = $"Flash GaN Charger {i}W";
                        img = chargerImgs[(i - 1) % chargerImgs.Length];
                        options = new List<string> { "1 Порт USB-C", "2 Порта Type-C + USB-A" };
                        features = new List<string> { "Технология GaN", "Быстрая зарядка PD", "Защита от перегрева" };
                        break;
                    case "Повербанки":
                        name = $"Flash PowerBank {i * 200} mAh";
                        img = powerbankImgs[(i - 1) % powerbankImgs.Length];
                        options = new List<string> { "Стандарт", "С беспроводной зарядкой MagSafe" };
                        features = new List<string> { "Литий-полимерный", "Индикатор заряда", "Умное распределение" };
                        break;
                    case "Кабели":
                        name = $"Flash Armor Cable {i}";
                        img = cableImgs[(i - 1) % cableImgs.Length];
                        options = new List<string> { "Длина 1.2 метра", "Длина 2.0 метра" };
                        features = new List<string> { "Нейлоновая оплетка", "Передача данных 480Mbps", "Усиленный штекер" };
                        break;
                }

                _products.Add(new Product
                {
                    Id = i,
                    Name = name,
                    Price = basePrice,
                    Category = category,
                    Description = $"Премиальный аксессуар линейки Flash под номером {i}. Разработан с использованием долговечных материалов, обеспечивает максимальную производительность, эргономичность и идеальную совместимость.",
                    ImageUrl = img,
                    AvailableOptions = options,
                    Features = features
                });
            }
        }

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index() => View();

        public IActionResult Catalog() => View(_products);

        public IActionResult Product(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return product == null ? RedirectToAction("Catalog") : View(product);
        }

        public IActionResult Bundles() => View();

        public IActionResult Community() => View();

        public IActionResult Support() => View();

        public IActionResult Cart() => View();

        public IActionResult Profile() => View();

        [HttpGet]
        public IActionResult Checkout() => View();

        [HttpPost]
        public IActionResult Checkout(string deliveryMethod)
        {
            return RedirectToAction("OrderSuccess");
        }

        public IActionResult OrderSuccess() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}