using FixTrack.Web.Models;

namespace FixTrack.Web.Data;

public static class DbInitializer
{
    public static void Seed(FixTrackDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Customers.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var loyalCustomer = new Customer
        {
            FullName = "Олена Коваленко",
            Phone = "+380671112233",
            Email = "olena.kovalenko@example.com",
            CreatedAt = now.AddMonths(-10)
        };

        var regularCustomer = new Customer
        {
            FullName = "Іван Мельник",
            Phone = "+380502223344",
            Email = "ivan.melnyk@example.com",
            CreatedAt = now.AddMonths(-4)
        };

        var almostLoyalCustomer = new Customer
        {
            FullName = "Марія Шевченко",
            Phone = "+380933334455",
            Email = "maria.shevchenko@example.com",
            CreatedAt = now.AddMonths(-6)
        };

        var busyOrdersCustomer = new Customer
        {
            FullName = "Дмитро Бондар",
            Phone = "+380634445566",
            Email = "dmytro.bondar@example.com",
            CreatedAt = now.AddMonths(-2)
        };

        context.Customers.AddRange(loyalCustomer, regularCustomer, almostLoyalCustomer, busyOrdersCustomer);
        context.SaveChanges();

        var olenaLaptop = new Device
        {
            CustomerId = loyalCustomer.Id,
            Category = "Ноутбук",
            Brand = "Lenovo",
            Model = "ThinkPad X1 Carbon",
            SerialNumber = "SN-LEN-9901"
        };

        var olenaPhone = new Device
        {
            CustomerId = loyalCustomer.Id,
            Category = "Смартфон",
            Brand = "Samsung",
            Model = "Galaxy S24",
            SerialNumber = "SN-SAM-4421"
        };

        var ivanLaptop = new Device
        {
            CustomerId = regularCustomer.Id,
            Category = "Ноутбук",
            Brand = "ASUS",
            Model = "ROG Zephyrus G14",
            SerialNumber = "SN-ASU-7710"
        };

        var mariaTablet = new Device
        {
            CustomerId = almostLoyalCustomer.Id,
            Category = "Планшет",
            Brand = "Apple",
            Model = "iPad Air M2",
            SerialNumber = "SN-APP-3318"
        };

        var dmytroPhone = new Device
        {
            CustomerId = busyOrdersCustomer.Id,
            Category = "Смартфон",
            Brand = "Xiaomi",
            Model = "14 Pro",
            SerialNumber = "SN-XIA-5502"
        };

        context.Devices.AddRange(olenaLaptop, olenaPhone, ivanLaptop, mariaTablet, dmytroPhone);
        context.SaveChanges();

        var techFree = new Technician
        {
            FullName = "Андрій Савченко",
            Specialization = "Ноутбуки та ПК",
            Phone = "+380671001010",
            IsActive = true
        };

        var techOverloaded = new Technician
        {
            FullName = "Сергій Ткаченко",
            Specialization = "Смартфони та планшети",
            Phone = "+380672002020",
            IsActive = true
        };

        var techIdle = new Technician
        {
            FullName = "Наталія Кравченко",
            Specialization = "Аудіо та дрібна електроніка",
            Phone = "+380673003030",
            IsActive = true
        };

        context.Technicians.AddRange(techFree, techOverloaded, techIdle);
        context.SaveChanges();

        var partDisplay = new SparePart
        {
            Name = "Дисплейний модуль OLED",
            Sku = "DSP-001",
            Category = "Екрани",
            StockQuantity = 8,
            UnitPrice = 2400.00m
        };

        var partBattery = new SparePart
        {
            Name = "Акумулятор Li-Ion 5000mAh",
            Sku = "BAT-002",
            Category = "Живлення",
            StockQuantity = 2, 
            UnitPrice = 850.00m
        };

        var partKeyboard = new SparePart
        {
            Name = "Клавіатура ноутбука з підсвіткою",
            Sku = "KBD-003",
            Category = "Комплектуючі",
            StockQuantity = 3, 
            UnitPrice = 1100.00m
        };

        var partCooling = new SparePart
        {
            Name = "Система охолодження та термопаста",
            Sku = "CLN-004",
            Category = "Охолодження",
            StockQuantity = 12,
            UnitPrice = 450.00m
        };

        var partPort = new SparePart
        {
            Name = "Роз'єм живлення USB-C",
            Sku = "PRT-005",
            Category = "Живлення",
            StockQuantity = 1,
            UnitPrice = 320.00m
        };

        context.SpareParts.AddRange(partDisplay, partBattery, partKeyboard, partCooling, partPort);
        context.SaveChanges();

        var orders = new List<RepairOrder>
        {
            new RepairOrder
            {
                TrackingCode = "FX-2026-1001",
                CustomerId = loyalCustomer.Id,
                DeviceId = olenaLaptop.Id,
                TechnicianId = techFree.Id,
                SparePartId = partCooling.Id,
                SparePartQuantity = 1,
                ProblemDescription = "Перегрівається ноутбук під час навантаження, шумний кулер.",
                Status = RepairOrderStatus.Issued,
                IsUrgent = false,
                LaborCost = 600m,
                PartsCost = 450m,
                TotalCost = 1050m,
                CreatedAt = now.AddDays(-125),
                CompletedAt = now.AddDays(-121),
                IssuedAt = now.AddDays(-120)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-1002",
                CustomerId = loyalCustomer.Id,
                DeviceId = olenaPhone.Id,
                TechnicianId = techOverloaded.Id,
                SparePartId = partPort.Id,
                SparePartQuantity = 1,
                ProblemDescription = "Не заряджається телефон через розхитаний порт USB-C.",
                Status = RepairOrderStatus.Issued,
                IsUrgent = false,
                LaborCost = 500m,
                PartsCost = 320m,
                TotalCost = 820m,
                CreatedAt = now.AddDays(-98),
                CompletedAt = now.AddDays(-96),
                IssuedAt = now.AddDays(-95)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-1003",
                CustomerId = loyalCustomer.Id,
                DeviceId = olenaLaptop.Id,
                TechnicianId = techFree.Id,
                SparePartId = partKeyboard.Id,
                SparePartQuantity = 1,
                ProblemDescription = "Не працюють клавіші верхнього ряду після залиття.",
                Status = RepairOrderStatus.Issued,
                IsUrgent = false,
                LaborCost = 700m,
                PartsCost = 1100m,
                TotalCost = 1800m,
                CreatedAt = now.AddDays(-35),
                CompletedAt = now.AddDays(-31),
                IssuedAt = now.AddDays(-30)
            },

            new RepairOrder
            {
                TrackingCode = "FX-2026-1004",
                CustomerId = almostLoyalCustomer.Id,
                DeviceId = mariaTablet.Id,
                TechnicianId = techFree.Id,
                ProblemDescription = "Заміна захисного скла та чистка динаміків.",
                Status = RepairOrderStatus.Issued,
                LaborCost = 400m,
                TotalCost = 400m,
                CreatedAt = now.AddDays(-80),
                CompletedAt = now.AddDays(-78),
                IssuedAt = now.AddDays(-77)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-1005",
                CustomerId = almostLoyalCustomer.Id,
                DeviceId = mariaTablet.Id,
                TechnicianId = techFree.Id,
                ProblemDescription = "Прошивка та налаштування системи після збою оновлення.",
                Status = RepairOrderStatus.Issued,
                LaborCost = 550m,
                TotalCost = 550m,
                CreatedAt = now.AddDays(-40),
                CompletedAt = now.AddDays(-39),
                IssuedAt = now.AddDays(-38)
            },

            new RepairOrder
            {
                TrackingCode = "FX-2026-1006",
                CustomerId = regularCustomer.Id,
                DeviceId = ivanLaptop.Id,
                TechnicianId = techFree.Id,
                ProblemDescription = "Не вмикається екран після падіння, індикатор живлення горить.",
                Status = RepairOrderStatus.InProgress,
                IsUrgent = true,
                LaborCost = 1000m,
                UrgencySurcharge = 300m,
                TotalCost = 1300m,
                CreatedAt = now.AddDays(-2)
            },

            new RepairOrder
            {
                TrackingCode = "FX-2026-2001",
                CustomerId = busyOrdersCustomer.Id,
                DeviceId = dmytroPhone.Id,
                TechnicianId = techOverloaded.Id,
                ProblemDescription = "Тріснув екран, сенсор спрацьовує частково.",
                Status = RepairOrderStatus.Received,
                CreatedAt = now.AddDays(-3)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-2002",
                CustomerId = busyOrdersCustomer.Id,
                DeviceId = dmytroPhone.Id,
                TechnicianId = techOverloaded.Id,
                ProblemDescription = "Швидко розряджається батарея на холоді.",
                Status = RepairOrderStatus.Diagnosing,
                CreatedAt = now.AddDays(-3)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-2003",
                CustomerId = busyOrdersCustomer.Id,
                DeviceId = dmytroPhone.Id,
                TechnicianId = techOverloaded.Id,
                ProblemDescription = "Не працює мікрофон під час дзвінків.",
                Status = RepairOrderStatus.InProgress,
                CreatedAt = now.AddDays(-2)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-2004",
                CustomerId = busyOrdersCustomer.Id,
                DeviceId = dmytroPhone.Id,
                TechnicianId = techOverloaded.Id,
                ProblemDescription = "Відходить кнопка живлення.",
                Status = RepairOrderStatus.InProgress,
                CreatedAt = now.AddDays(-1)
            },
            new RepairOrder
            {
                TrackingCode = "FX-2026-2005",
                CustomerId = busyOrdersCustomer.Id,
                DeviceId = dmytroPhone.Id,
                TechnicianId = techOverloaded.Id,
                ProblemDescription = "Профілактична чистка після потрапляння вологи.",
                Status = RepairOrderStatus.Ready,
                LaborCost = 700m,
                TotalCost = 700m,
                CreatedAt = now.AddDays(-4),
                CompletedAt = now.AddHours(-6)
            }
        };

        context.RepairOrders.AddRange(orders);
        context.SaveChanges();
    }
}
