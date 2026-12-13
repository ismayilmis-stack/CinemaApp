using System.Drawing;
using System.Globalization;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;
using CinemaApp.DAL.Interfaces;
using Pastel;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// Rejimi buradan dəyiş: StorageType.File və ya StorageType.InMemory
var services = new CinemaServices(StorageType.File);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("============================================".Pastel("#ffcc33"));
    Console.WriteLine("        KİNO BİLET İDARƏETMƏ SİSTEMİ        ".Pastel("#ffcc33"));
    Console.WriteLine("============================================".Pastel("#ffcc33"));
    Console.WriteLine("1. Filmlər (List / Axtar / Əlavə et / Yenilə / Sil)".Pastel(Color.White));
    Console.WriteLine("2. Seanslar (List / Əlavə et / Yenilə / Sil)".Pastel(Color.White));
    Console.WriteLine("3. Biletlər (Oturacaq xəritəsi / Sat / Qaytar / Seans üzrə bax)".Pastel(Color.White));
    Console.WriteLine("4. Hesabatlar (Film gəliri / Seans doluluğu)".Pastel(Color.White));
    Console.WriteLine("0. Çıxış".Pastel(Color.Silver));

    int choice = ReadInt("Seçiminiz: ".Pastel(Color.Cyan), min: 0, max: 4);
    if (choice == 0)
        break;

    try
    {
        switch (choice)
        {
            case 1:
                MoviesMenu(services);
                break;
            case 2:
                SessionsMenu(services);
                break;
            case 3:
                TicketsMenu(services);
                break;
            case 4:
                ReportsMenu(services);
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}".Pastel(Color.Crimson));
    }
}

void MoviesMenu(CinemaServices svc)
{
    Console.WriteLine("\n--- FİLMLƏR ---".Pastel("#ffcc33"));
    Console.WriteLine("1. Bütün filmlər");
    Console.WriteLine("2. Ada görə axtar");
    Console.WriteLine("3. Film əlavə et");
    Console.WriteLine("4. Filmi yenilə");
    Console.WriteLine("5. Filmi sil");

    int op = ReadInt("Əməliyyat: ".Pastel(Color.Cyan), 1, 5);
    switch (op)
    {
        case 1:
            PrintMovies(svc.Movies.GetAll());
            break;
        case 2:
            string q = ReadNonEmpty("Axtarış sözü (boş = hamısı): ", allowEmpty: true);
            PrintMovies(svc.Movies.SearchByTitle(q));
            break;
        case 3:
            var newMovie = new CinemaApp.BLL.DTOs.MovieDto
            {
                Title = ReadNonEmpty("Film adı: "),
                Genre = ReadNonEmpty("Janr: "),
                DurationMinutes = ReadInt("Müddət (dəqiqə): ", 1, 1000),
                AgeLimit = ReadInt("Yaş həddi (0/6/12/16/18): ", 0, 99)
            };
            svc.Movies.Add(newMovie);
            Console.WriteLine($"Film əlavə olundu. ID: {newMovie.Id}".Pastel(Color.LimeGreen));
            break;
        case 4:
            PrintMovies(svc.Movies.GetAll());
            int updId = ReadInt("Yenilənəcək film ID: ", 1, int.MaxValue);
            CinemaApp.BLL.DTOs.MovieDto existing = svc.Movies.GetById(updId);
            existing.Title = ReadNonEmpty($"Yeni ad ({existing.Title}): ");
            existing.Genre = ReadNonEmpty($"Yeni janr ({existing.Genre}): ");
            existing.DurationMinutes = ReadInt($"Yeni müddət ({existing.DurationMinutes}): ", 1, 1000);
            existing.AgeLimit = ReadInt($"Yeni yaş həddi ({existing.AgeLimit}): ", 0, 99);
            svc.Movies.Update(existing);
            Console.WriteLine("Film yeniləndi.".Pastel(Color.LimeGreen));
            break;
        case 5:
            PrintMovies(svc.Movies.GetAll());
            int delId = ReadInt("Silinəcək film ID: ", 1, int.MaxValue);
            svc.Movies.Delete(delId);
            Console.WriteLine("Film silindi.".Pastel(Color.LimeGreen));
            break;
    }
}

void SessionsMenu(CinemaServices svc)
{
    Console.WriteLine("\n--- SEANSLAR ---".Pastel("#ffcc33"));
    Console.WriteLine("1. Bütün seanslar");
    Console.WriteLine("2. Yeni seans əlavə et");
    Console.WriteLine("3. Seansı yenilə (vaxt / qiymət / film / zal)");
    Console.WriteLine("4. Seansı sil");

    int op = ReadInt("Əməliyyat: ".Pastel(Color.Cyan), 1, 4);
    switch (op)
    {
        case 1:
            PrintSessions(svc.Sessions.GetAllSorted());
            break;
        case 2:
            PrintMovies(svc.Movies.GetAll());
            var dto = new SessionDto
            {
                MovieId = ReadInt("Film ID: ", 1, int.MaxValue),
                Hall = ReadInt("Zal nömrəsi (1-3): ", 1, 50),
                StartTime = ReadDateTime("Başlama vaxtı (yyyy-MM-dd HH:mm): "),
                Price = ReadDecimal("Qiymət (AZN): ", 0.01m, 10000m)
            };
            svc.Sessions.Add(dto);
            Console.WriteLine($"Seans yaradıldı. ID: {dto.Id}".Pastel(Color.LimeGreen));
            break;
        case 3:
            PrintSessions(svc.Sessions.GetAllSorted());
            int sessionId = ReadInt("Yenilənəcək seans ID: ", 1, int.MaxValue);
            var existing = svc.Sessions.GetById(sessionId);
            existing.MovieId = ReadInt($"Film ID ({existing.MovieId}): ", 1, int.MaxValue);
            existing.Hall = ReadInt($"Zal ({existing.Hall}): ", 1, 50);
            existing.StartTime = ReadDateTime($"Başlama vaxtı ({existing.StartTime:yyyy-MM-dd HH:mm}): ");
            existing.Price = ReadDecimal($"Qiymət ({existing.Price:0.00}): ", 0.01m, 10000m);
            svc.Sessions.Update(existing);
            Console.WriteLine("Seans yeniləndi (əvvəl satılmış biletlərin qiyməti dəyişmir).".Pastel(Color.LimeGreen));
            break;
        case 4:
            PrintSessions(svc.Sessions.GetAllSorted());
            int delSessionId = ReadInt("Silinəcək seans ID: ", 1, int.MaxValue);
            svc.Sessions.Delete(delSessionId);
            Console.WriteLine("Seans silindi.".Pastel(Color.LimeGreen));
            break;
    }
}

void TicketsMenu(CinemaServices svc)
{
    Console.WriteLine("\n--- BİLETLƏR ---".Pastel("#ffcc33"));
    Console.WriteLine("1. Oturacaq xəritəsinə bax");
    Console.WriteLine("2. Bilet sat");
    Console.WriteLine("3. Bileti qaytar (refund)");
    Console.WriteLine("4. Seansın satılmış biletləri");

    int op = ReadInt("Əməliyyat: ".Pastel(Color.Cyan), 1, 4);
    switch (op)
    {
        case 1:
            PrintSessions(svc.Sessions.GetAllSorted());
            int sid1 = ReadInt("Seans ID: ", 1, int.MaxValue);
            PrintSeatMap(svc.Tickets.GetSeatMap(sid1));
            break;
        case 2:
            PrintSessions(svc.Sessions.GetAllSorted());
            int sid2 = ReadInt("Seans ID: ", 1, int.MaxValue);
            PrintSeatMap(svc.Tickets.GetSeatMap(sid2));
            int row = ReadInt("Sıra: ", 1, 50);
            int seat = ReadInt("Yer: ", 1, 50);
            string name = ReadNonEmpty("Müştərinin adı: ");
            int age = ReadInt("Müştərinin yaşı: ", 1, 130);

            var ticket = svc.Tickets.SellTicket(sid2, row, seat, name, age);
            Console.WriteLine($"Bilet satıldı! Bilet ID: {ticket.Id}, Qiymət: {ticket.Price:0.00} AZN".Pastel(Color.LimeGreen));
            break;
        case 3:
            int tid = ReadInt("Qaytarılacaq bilet ID: ", 1, int.MaxValue);
            var refunded = svc.Tickets.RefundTicket(tid);
            Console.WriteLine($"Bilet #{refunded.Id} qaytarıldı ({refunded.CustomerName}, Sıra {refunded.Row}/Yer {refunded.Seat}).".Pastel(Color.LimeGreen));
            break;
        case 4:
            PrintSessions(svc.Sessions.GetAllSorted());
            int sid4 = ReadInt("Seans ID: ", 1, int.MaxValue);
            var list = svc.Tickets.GetBySession(sid4);
            if (list.Count == 0)
            {
                Console.WriteLine("Bu seans üzrə bilet yoxdur.".Pastel(Color.Silver));
                break;
            }
            Console.WriteLine();
            Console.WriteLine($"{"ID",-4} {"Film",-18} {"Zal",-4} {"Yer",-8} {"Müştəri",-15} {"Qiymət",9}".Pastel("#ffcc33"));
            Console.WriteLine(new string('-', 62).Pastel(Color.Gray));
            foreach (var t in list)
            {
                Console.WriteLine($"{t.Id,-4} {Cut(t.MovieTitle, 18),-18} {t.Hall,-4} {$"S{t.Row}-Y{t.Seat}",-8} {Cut(t.CustomerName, 15),-15} {$"{t.Price,6:0.00} AZN".Pastel(Color.LimeGreen)}");
            }
            break;
    }
}

void ReportsMenu(CinemaServices svc)
{
    Console.WriteLine("\n--- HESABATLAR ---".Pastel("#ffcc33"));
    Console.WriteLine("1. Filmlər üzrə gəlir hesabatı");
    Console.WriteLine("2. Seanslar üzrə doluluq hesabatı");

    int op = ReadInt("Əməliyyat: ".Pastel(Color.Cyan), 1, 2);
    if (op == 1)
    {
        var rows = svc.Reports.GetMovieRevenueReport(out int totalTickets, out decimal totalRevenue);
        Console.WriteLine();
        Console.WriteLine($"{"ID",-4} {"Film",-20} {"Satılan bilet",13} {"Gəlir",12}".Pastel("#ffcc33"));
        Console.WriteLine(new string('-', 53).Pastel(Color.Gray));
        foreach (var r in rows)
        {
            Console.WriteLine($"{r.MovieId,-4} {Cut(r.MovieTitle, 20),-20} {r.TicketCount,13} {$"{r.TotalRevenue,9:0.00} AZN".Pastel(Color.LimeGreen)}");
        }
        Console.WriteLine(new string('-', 53).Pastel(Color.Gray));
        Console.WriteLine($"{"CƏMİ",-25} {totalTickets,13} {$"{totalRevenue,9:0.00} AZN".Pastel("#ffcc33")}");
    }
    else
    {
        var rows = svc.Reports.GetSessionOccupancyReport();
        Console.WriteLine();
        Console.WriteLine($"{"ID",-4} {"Film",-18} {"Zal",-4} {"Vaxt",-16} {"Yer",7} {"Doluluq",8}".Pastel("#ffcc33"));
        Console.WriteLine(new string('-', 61).Pastel(Color.Gray));
        foreach (var r in rows)
        {
            Color pctColor = r.OccupancyPercent >= 50
                ? Color.LimeGreen
                : r.OccupancyPercent > 0
                    ? Color.Gold
                    : Color.Crimson;

            Console.WriteLine($"{r.SessionId,-4} {Cut(r.MovieTitle, 18),-18} {r.Hall,-4} {r.StartTime:yyyy-MM-dd HH:mm} {$"{r.SoldCount}/{r.Capacity}",7} {$"{r.OccupancyPercent,7:0.0}%".Pastel(pctColor)}");
        }
    }
}

void PrintMovies(IEnumerable<CinemaApp.BLL.DTOs.MovieDto> movies)
{
    var list = movies.ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("Film tapılmadı.".Pastel(Color.Silver));
        return;
    }
    Console.WriteLine();
    Console.WriteLine($"{"ID",-4} {"Ad",-20} {"Janr",-14} {"Müddət",9} {"Yaş",5}".Pastel("#ffcc33"));
    Console.WriteLine(new string('-', 56).Pastel(Color.Gray));
    foreach (var m in list)
    {
        Console.WriteLine($"{m.Id,-4} {Cut(m.Title, 20),-20} {Cut(m.Genre, 14),-14} {$"{m.DurationMinutes} dəq",9} {$"{m.AgeLimit}+".Pastel(Color.Cyan),5}");
    }
}

void PrintSessions(IEnumerable<SessionDto> sessions)
{
    var list = sessions.ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("Seans tapılmadı.".Pastel(Color.Silver));
        return;
    }
    Console.WriteLine();
    Console.WriteLine($"{"ID",-4} {"Film",-18} {"Zal",-4} {"Başlama",-16} {"Qiymət",11}".Pastel("#ffcc33"));
    Console.WriteLine(new string('-', 58).Pastel(Color.Gray));
    foreach (var s in list)
    {
        Console.WriteLine($"{s.Id,-4} {Cut(s.MovieTitle, 18),-18} {s.Hall,-4} {s.StartTime:yyyy-MM-dd HH:mm} {$"{s.Price,7:0.00} AZN".Pastel(Color.LimeGreen)}");
    }
}

void PrintSeatMap(SeatMapDto map)
{
    Console.WriteLine($"\nSeans #{map.SessionId} — {map.MovieTitle.Pastel(Color.White)} (Zal {map.Hall}, {map.StartTime:yyyy-MM-dd HH:mm}, {$"{map.Price:0.00} AZN".Pastel("#ffcc33")}, {map.AgeLimit}+)");
    Console.WriteLine("        ====== EKRAN ======".Pastel(Color.Cyan));
    var soldSet = map.SoldSeats.ToHashSet();

    for (int r = 1; r <= map.Rows; r++)
    {
        Console.Write($"Sıra {r}: ".Pastel(Color.Silver));
        for (int s = 1; s <= map.SeatsPerRow; s++)
        {
            bool taken = soldSet.Contains(new SeatPosition(r, s));
            Console.Write(taken ? "[X] ".Pastel(Color.Crimson) : $"[{s}] ".Pastel(Color.LimeGreen));
        }
        Console.WriteLine();
    }
}

string Cut(string text, int maxLen)
{
    if (string.IsNullOrEmpty(text) || text.Length <= maxLen)
        return text ?? "";
    return text[..(maxLen - 1)] + "…";
}

string ReadNonEmpty(string prompt, bool allowEmpty = false)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Trim();
        if (allowEmpty || !string.IsNullOrWhiteSpace(input))
            return input;
        Console.WriteLine("Dəyər boş ola bilməz. Yenidən daxil edin.".Pastel(Color.Crimson));
    }
}

int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string raw = (Console.ReadLine() ?? "").Trim();
        if (int.TryParse(raw, out int val) && val >= min && val <= max)
            return val;
        Console.WriteLine($"Zəhmət olmasa {min} ilə {max} arasında tam ədəd daxil edin.".Pastel(Color.Crimson));
    }
}

decimal ReadDecimal(string prompt, decimal min, decimal max)
{
    while (true)
    {
        Console.Write(prompt);
        string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val >= min && val <= max)
            return val;
        Console.WriteLine($"Zəhmət olmasa {min} ilə {max} arasında düzgün məbləğ daxil edin.".Pastel(Color.Crimson));
    }
}

DateTime ReadDateTime(string prompt)
{
    string[] formats = ["yyyy-MM-dd HH:mm", "dd.MM.yyyy HH:mm", "yyyy-MM-ddTHH:mm"];
    while (true)
    {
        Console.Write(prompt);
        string raw = (Console.ReadLine() ?? "").Trim();
        if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            return dt;
        Console.WriteLine("Tarix formatı səhvdir. Nümunə: 2026-12-20 19:30".Pastel(Color.Crimson));
    }
}